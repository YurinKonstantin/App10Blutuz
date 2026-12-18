using System;
using BluetoothManager;

namespace BluetoothManager.Tests
{
    /// <summary>
    /// Dependency-free runner: the host's VSTest testhost cannot open a parent-process handle,
    /// so the same policy cases are exercised directly with a non-zero exit on failure.
    /// </summary>
    internal static class Program
    {
        private static int _passed;
        private static int _failed;

        private static int Main()
        {
            Run("PurchasedStoreLicense_GrantsPurchasedAccess", () =>
                Equal(ProAccessKind.Purchased, ProAccessPolicy.Decide(StoreLicenseSignal.Purchased, false, false)));
            Run("StoreFailure_GrantsProWhenNothingWasPurchasedOrTrialStarted", () =>
                Equal(ProAccessKind.ErrorFallback, ProAccessPolicy.Decide(StoreLicenseSignal.Unavailable, false, false)));
            foreach (bool confirmed in new[] { false, true })
            foreach (bool trial in new[] { false, true })
                Run($"StoreFailure_AlwaysGrantsPro_confirmed={confirmed}_trial={trial}", () =>
                    Equal(ProAccessKind.ErrorFallback, ProAccessPolicy.Decide(StoreLicenseSignal.Unavailable, confirmed, trial)));
            Run("ConfirmedPurchase_SurvivesIncompleteNegativeStoreResult", () =>
                Equal(ProAccessKind.Purchased, ProAccessPolicy.Decide(StoreLicenseSignal.NotPurchased, true, false)));
            Run("ActiveTrial_WithoutPurchase_GivesOnlyTrialAccess", () =>
                Equal(ProAccessKind.Trial, ProAccessPolicy.Decide(StoreLicenseSignal.NotPurchased, false, true)));
            Run("ExpiredTrial_WithoutPurchase_RemainsFree", () =>
                Equal(ProAccessKind.Free, ProAccessPolicy.Decide(StoreLicenseSignal.NotPurchased, false, false)));
            Console.WriteLine($"Passed={_passed} Failed={_failed}");
            return _failed == 0 ? 0 : 1;
        }

        private static void Run(string name, Action body)
        {
            try
            {
                body();
                _passed++;
                Console.WriteLine("PASS " + name);
            }
            catch (Exception ex)
            {
                _failed++;
                Console.WriteLine("FAIL " + name + ": " + ex.Message);
            }
        }

        private static void Equal(ProAccessKind expected, ProAccessKind actual)
        {
            if (expected != actual)
                throw new InvalidOperationException($"Expected {expected}, got {actual}");
        }
    }
}
