using System;
using System.Globalization;
using System.Threading.Tasks;
using Windows.Services.Store;
using WinRT.Interop;
using BluetoothManager.Services;

namespace BluetoothManager
{
    public enum PurchaseOutcome
    {
        Succeeded = 0,
        Cancelled = 1,
        Failed = 2
    }

    public enum LicenseCheckOutcome
    {
        NotChecked = 0,
        Purchased = 1,
        NotPurchased = 2,
        Failed = 3
    }

    public static class LicenseManager
    {
        private static StoreContext? _storeContext;
        private const string ProStoreId = "9NF72H80049N";
        public const int TrialDurationDays = 14;

        public static bool IsProUser { get; private set; }
        public static ProAccessKind AccessKind { get; private set; } = ProAccessKind.Free;
        public static int TrialDaysRemaining { get; private set; }
        public static LicenseCheckOutcome LastCheckOutcome { get; private set; } = LicenseCheckOutcome.NotChecked;
        public static string? LastCheckError { get; private set; }
        public static bool IsTrialActive => AccessKind == ProAccessKind.Trial;
        public static bool IsTrialExpired =>
            AccessKind == ProAccessKind.Free && !string.IsNullOrEmpty(AppSettings.TrialStartedUtc);
        public static event Action? StatusChanged;

        private static string? _cachedPrice;
        private static string? _cachedBasePrice;

        private static void InitializeContext()
        {
            if (_storeContext == null)
            {
                _storeContext = StoreContext.GetDefault();
                var windowHandle = WindowNative.GetWindowHandle(App.MainWindow);
                InitializeWithWindow.Initialize(_storeContext, windowHandle);
            }
        }

        /// <summary>
        /// Checks the separately sold PRO add-on. A base-app purchase or its trial never grants
        /// PRO. Any failure to obtain/interpret the Store license is fail-open for PRO access:
        /// a paying or potentially paying user must not be locked out by Store/network defects.
        /// </summary>
        public static async Task CheckLicenseAsync(bool startTrialIfNeeded = false)
        {
            try
            {
                InitializeContext();
                StoreAppLicense? appLicense = await _storeContext!.GetAppLicenseAsync();
                if (appLicense == null)
                    throw new InvalidOperationException("Store returned no application license.");

                var addonLicenses = appLicense.AddOnLicenses;
                if (addonLicenses == null)
                    throw new InvalidOperationException("Store returned no add-on licenses collection.");

                if (addonLicenses.TryGetValue(ProStoreId, out var license) &&
                    license != null && license.IsActive)
                {
                    AppSettings.ProPurchaseConfirmed = true;
                    LastCheckOutcome = LicenseCheckOutcome.Purchased;
                    LastCheckError = null;
                    SetAccess(ProAccessPolicy.Decide(
                        StoreLicenseSignal.Purchased, true, false), 0);
                    return;
                }

                LastCheckOutcome = LicenseCheckOutcome.NotPurchased;
                LastCheckError = null;

                // Last-known-good: a device that previously had a confirmed paid PRO license is
                // never downgraded merely because a later Store read is incomplete/stale.
                if (AppSettings.ProPurchaseConfirmed)
                {
                    SetAccess(ProAccessPolicy.Decide(
                        StoreLicenseSignal.NotPurchased, true, false), 0);
                    return;
                }

                ApplyTrialOrFree(startTrialIfNeeded);
            }
            catch (Exception ex)
            {
                LastCheckOutcome = LicenseCheckOutcome.Failed;
                LastCheckError = $"{ex.GetType().Name}: {ex.Message}";
                AppLog.Error("License", "CheckLicenseAsync", ex);
                SetAccess(ProAccessPolicy.Decide(
                    StoreLicenseSignal.Unavailable,
                    AppSettings.ProPurchaseConfirmed,
                    false), 0);
            }
        }

        public static async Task<PurchaseOutcome> RequestPurchaseAsync()
        {
            try
            {
                InitializeContext();
                StorePurchaseResult result = await _storeContext!.RequestPurchaseAsync(ProStoreId);

                switch (result.Status)
                {
                    case StorePurchaseStatus.Succeeded:
                    case StorePurchaseStatus.AlreadyPurchased:
                        AppSettings.ProPurchaseConfirmed = true;
                        LastCheckOutcome = LicenseCheckOutcome.Purchased;
                        LastCheckError = null;
                        SetAccess(ProAccessPolicy.Decide(
                            StoreLicenseSignal.Purchased, true, false), 0);
                        return PurchaseOutcome.Succeeded;
                    case StorePurchaseStatus.NotPurchased:
                        // User closed the Store dialog — not an error.
                        return PurchaseOutcome.Cancelled;
                    default:
                        AppLog.Error("Purchase", $"RequestPurchaseAsync status={result.Status}", null);
                        return PurchaseOutcome.Failed;
                }
            }
            catch (Exception ex)
            {
                AppLog.Error("Purchase", "RequestPurchaseAsync", ex);
                return PurchaseOutcome.Failed;
            }
        }

        /// <summary>
        /// Localized PRO price from the Store (e.g. "$4.99"). BasePrice is set only while a sale is running.
        /// Returns nulls when the Store is unreachable (sideload / offline).
        /// </summary>
        public static async Task<(string? Price, string? BasePrice)> GetProPriceAsync()
        {
            if (_cachedPrice != null)
                return (_cachedPrice, _cachedBasePrice);

            try
            {
                InitializeContext();
                StoreProductQueryResult query = await _storeContext!.GetStoreProductsAsync(
                    new[] { "Durable" }, new[] { ProStoreId });

                if (query.ExtendedError == null &&
                    query.Products.TryGetValue(ProStoreId, out StoreProduct? product) &&
                    product?.Price != null &&
                    !string.IsNullOrEmpty(product.Price.FormattedPrice))
                {
                    _cachedPrice = product.Price.FormattedPrice;
                    _cachedBasePrice = product.Price.IsOnSale &&
                        product.Price.FormattedBasePrice != product.Price.FormattedPrice
                        ? product.Price.FormattedBasePrice
                        : null;
                }
            }
            catch (Exception ex)
            {
                // Price lookup failing must not revoke access or block the rest of the app.
                AppLog.Error("Purchase", "GetProPriceAsync", ex);
            }

            return (_cachedPrice, _cachedBasePrice);
        }

        /// <summary>Shared Store context (window-initialized) for rating and other Store dialogs.</summary>
        public static StoreContext GetStoreContext()
        {
            InitializeContext();
            return _storeContext!;
        }

        private static void SetAccess(ProAccessKind kind, int trialDaysRemaining)
        {
            AccessKind = kind;
            IsProUser = kind is ProAccessKind.Purchased or ProAccessKind.Trial or ProAccessKind.ErrorFallback;
            TrialDaysRemaining = kind == ProAccessKind.Trial ? trialDaysRemaining : 0;
            StatusChanged?.Invoke();
        }

        private static void ApplyTrialOrFree(bool startTrialIfNeeded)
        {
            if (startTrialIfNeeded)
                EnsureTrialStarted();

            if (!TryGetTrialStart(out DateTimeOffset start))
            {
                SetAccess(ProAccessPolicy.Decide(
                    StoreLicenseSignal.NotPurchased, false, false), 0);
                return;
            }

            var end = start.AddDays(TrialDurationDays);
            var remaining = (end - DateTimeOffset.UtcNow).TotalDays;

            if (remaining > 0)
            {
                int days = Math.Max(1, (int)Math.Ceiling(remaining));
                SetAccess(ProAccessPolicy.Decide(
                    StoreLicenseSignal.NotPurchased, false, true), days);
            }
            else
            {
                SetAccess(ProAccessPolicy.Decide(
                    StoreLicenseSignal.NotPurchased, false, false), 0);
            }
        }

        private static void EnsureTrialStarted()
        {
            if (!string.IsNullOrEmpty(AppSettings.TrialStartedUtc))
                return;

            AppSettings.TrialStartedUtc = DateTimeOffset.UtcNow.ToString("o", CultureInfo.InvariantCulture);
        }

        private static bool TryGetTrialStart(out DateTimeOffset start)
        {
            start = default;
            string raw = AppSettings.TrialStartedUtc;
            if (string.IsNullOrEmpty(raw))
                return false;

            return DateTimeOffset.TryParse(raw, CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind, out start);
        }
    }
}
