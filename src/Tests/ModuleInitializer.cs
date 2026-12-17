public static class ModuleInitializer
{
    #region enable

    [ModuleInitializer]
    public static void Initialize() =>
        VerifyNServiceBus.Initialize();

    #endregion

    [ModuleInitializer]
    public static void InitializeOther()
    {
        VerifierSettings.AddExtraSettings(_ => _.OmitTrailingIndentSpace = true);
        VerifyNServiceBus.AddSharedHeaders(
            new Dictionary<string, string>
            {
                {
                    "sharedKey", "sharedValue"
                }
            });
        VerifierSettings.InitializePlugins();
    }
}