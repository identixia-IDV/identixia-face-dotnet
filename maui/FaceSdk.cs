using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Identixia.FaceSDK.Native
{
    public sealed class FaceSdk
    {
        static FaceSdk()
        {
            NativeLibrary.SetDllImportResolver(typeof(FaceSdk).Assembly, ResolveNative);
        }

        private static IntPtr ResolveNative(string name, System.Reflection.Assembly assembly, DllImportSearchPath? path)
        {
            if (name != "identixia_face") return IntPtr.Zero;
            if (OperatingSystem.IsIOS() || OperatingSystem.IsMacCatalyst() || OperatingSystem.IsTvOS())
            {
                if (NativeLibrary.TryLoad("@rpath/IdentixiaFaceSDK.framework/IdentixiaFaceSDK", assembly, path, out var ios))
                    return ios;
                if (NativeLibrary.TryLoad("IdentixiaFaceSDK", assembly, path, out ios))
                    return ios;
            }
            return IntPtr.Zero;
        }

        [DllImport("identixia_face", CallingConvention = CallingConvention.Cdecl)]
        private static extern uint ix_face_abi_version();
        [DllImport("identixia_face", CallingConvention = CallingConvention.Cdecl)]
        private static extern int ix_face_create(ref Request config, out IntPtr ctx, out IntPtr result);
        [DllImport("identixia_face", CallingConvention = CallingConvention.Cdecl)]
        private static extern int ix_face_execute(IntPtr ctx, ref Request req, out IntPtr result);
        [DllImport("identixia_face", CallingConvention = CallingConvention.Cdecl)]
        private static extern Bytes ix_face_result_json(IntPtr result);
        [DllImport("identixia_face", CallingConvention = CallingConvention.Cdecl)]
        private static extern void ix_face_result_release(IntPtr result);
        [DllImport("identixia_face", CallingConvention = CallingConvention.Cdecl)]
        private static extern void ix_face_destroy(IntPtr ctx);
        [DllImport("identixia_face", CallingConvention = CallingConvention.Cdecl)]
        private static extern int ix_face_activate(byte[] license);

        [StructLayout(LayoutKind.Sequential)]
        private struct Bytes { public IntPtr ptr; public UIntPtr len; }

        [StructLayout(LayoutKind.Sequential)]
        private struct Part { public Bytes name; public Bytes data; }

        [StructLayout(LayoutKind.Sequential)]
        private struct Request
        {
            public uint struct_size;
            public Bytes json;
            public IntPtr parts;
            public UIntPtr part_count;
        }

        public static void Activate(string license)
        {
            if (ix_face_activate(Encoding.UTF8.GetBytes(license + "\0")) != 0)
                throw new InvalidOperationException("license was not accepted");
        }

        public static IntPtr Open(string configJson)
        {
            if ((ix_face_abi_version() >> 16) != 1) throw new InvalidOperationException("ABI major is not 1");
            using var call = new NativeCall(configJson, null);
            int status = ix_face_create(ref call.Request, out var ctx, out var result);
            var reason = "";
            if (result != IntPtr.Zero)
            {
                var blob = ix_face_result_json(result);
                reason = ": " + (Marshal.PtrToStringUTF8(blob.ptr, checked((int)blob.len)) ?? "");
                ix_face_result_release(result);
            }
            if (status != 0 || ctx == IntPtr.Zero) throw new InvalidOperationException($"open failed (status {status}){reason}");
            return ctx;
        }

        public static string Execute(IntPtr ctx, string requestJson, IDictionary<string, byte[]> parts = null)
        {
            using var call = new NativeCall(requestJson, parts);
            ix_face_execute(ctx, ref call.Request, out var result);
            if (result == IntPtr.Zero) throw new InvalidOperationException("execute failed");
            var blob = ix_face_result_json(result);
            var text = Marshal.PtrToStringUTF8(blob.ptr, checked((int)blob.len)) ?? "";
            ix_face_result_release(result);
            return text;
        }

        public static void Close(IntPtr ctx) => ix_face_destroy(ctx);

        private sealed class NativeCall : IDisposable
        {
            private readonly List<GCHandle> pins = new List<GCHandle>();
            private GCHandle partPin;
            public Request Request;

            public NativeCall(string json, IDictionary<string, byte[]> parts)
            {
                var jsonBytes = Encoding.UTF8.GetBytes(json);
                pins.Add(GCHandle.Alloc(jsonBytes, GCHandleType.Pinned));
                Request = new Request
                {
                    struct_size = (uint)Marshal.SizeOf<Request>(),
                    json = new Bytes { ptr = pins[0].AddrOfPinnedObject(), len = (UIntPtr)jsonBytes.Length },
                };
                if (parts == null || parts.Count == 0) return;
                var raw = new Part[parts.Count];
                int i = 0;
                foreach (var item in parts)
                {
                    var name = Encoding.UTF8.GetBytes(item.Key);
                    var data = item.Value ?? Array.Empty<byte>();
                    pins.Add(GCHandle.Alloc(name, GCHandleType.Pinned));
                    pins.Add(GCHandle.Alloc(data.Length == 0 ? new byte[1] : data, GCHandleType.Pinned));
                    raw[i++] = new Part
                    {
                        name = new Bytes { ptr = pins[pins.Count - 2].AddrOfPinnedObject(), len = (UIntPtr)name.Length },
                        data = new Bytes { ptr = pins[pins.Count - 1].AddrOfPinnedObject(), len = (UIntPtr)data.Length },
                    };
                }
                partPin = GCHandle.Alloc(raw, GCHandleType.Pinned);
                Request.parts = partPin.AddrOfPinnedObject();
                Request.part_count = (UIntPtr)raw.Length;
            }

            public void Dispose()
            {
                if (partPin.IsAllocated) partPin.Free();
                foreach (var pin in pins) if (pin.IsAllocated) pin.Free();
            }
        }
    }
}
