using Identixia.FaceSDK.Native;

namespace Identixia.FaceSDK.Maui
{
    public sealed class IdentixiaFaceSdk
    {
        private IntPtr ctx;

        public void Open(string configJson) => ctx = FaceSdk.Open(configJson);

        public string Execute(string requestJson, IDictionary<string, byte[]> parts) => FaceSdk.Execute(ctx, requestJson, parts);

        public void Close()
        {
            if (ctx != IntPtr.Zero) FaceSdk.Close(ctx);
            ctx = IntPtr.Zero;
        }
    }
}
