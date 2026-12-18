namespace BluetoothManager
{
    public enum ProAccessKind
    {
        Free = 0,
        Trial = 1,
        Purchased = 2,
        /// <summary>Store could not be checked; PRO is intentionally granted.</summary>
        ErrorFallback = 3
    }

    public enum StoreLicenseSignal
    {
        Purchased = 0,
        NotPurchased = 1,
        Unavailable = 2
    }

    /// <summary>Pure decision table for PRO access; independent from WinRT and testable.</summary>
    public static class ProAccessPolicy
    {
        public static ProAccessKind Decide(
            StoreLicenseSignal storeSignal,
            bool hasConfirmedPurchase,
            bool trialActive)
        {
            if (storeSignal == StoreLicenseSignal.Unavailable)
                return ProAccessKind.ErrorFallback;
            if (storeSignal == StoreLicenseSignal.Purchased || hasConfirmedPurchase)
                return ProAccessKind.Purchased;
            return trialActive ? ProAccessKind.Trial : ProAccessKind.Free;
        }
    }
}
