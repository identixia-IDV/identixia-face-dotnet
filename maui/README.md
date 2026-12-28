# Identixia FaceSDK for .NET MAUI

On-device face recognition, face detection, and liveness detection.

## Install

```bash
dotnet add package Identixia.FaceSdk --version 2.0.1
```

Use `Identixia.FaceSDK.Maui.IdentixiaFaceSdk` for open/execute/close, or `Identixia.Workspace.IdentixiaBridge` for the hybrid workspace calls.

The package carries the Android AAR and the iOS `IdentixiaFaceSDK.xcframework`. Restore on Windows or a Mac; iOS apps still build on a Mac with Xcode.

## Models, license, and grant

This package does not contain models. Download the edition you licensed:

```
https://downloads.identixia.com/facesdk/2.0.1/models/
```

Ship `catalog.ixm`, the model files, `license.txt`, and `grant.json` with the app or server.
A license key is required to open the models.
