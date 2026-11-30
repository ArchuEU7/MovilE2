public static class PlatformServiceFactory
{
    public static IHapticService CrearHaptica()
    {
#if UNITY_EDITOR
        return new EditorHapticService();
#elif UNITY_ANDROID
        return new AndroidHapticService();
#elif UNITY_IOS
        return new IOSHapticService();
#else
        return new EditorHapticService();
#endif
    }

    public static ITapInput CrearEntrada()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        return new MouseTapInput();
#else
        return new TouchTapInput();
#endif
    }
}