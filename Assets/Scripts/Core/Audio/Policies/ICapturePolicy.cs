namespace Pampero.SpectralAudio.Capture
{
    public interface ICapturePolicy
    {
        void Activate(CapturePolicyContext context, PolicyParamsSO parameters);
        void Deactivate();
        void OnUpdate();    // main thread
        void OnAudioTick(); // por bloque si es necesario
    }
}