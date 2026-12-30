# Identixia FaceSDK for .NET MAUI

On-device face recognition, face detection, and liveness detection.

## Install

```bash
dotnet add package Identixia.FaceSdk --version 2.0.4
```

Use `Identixia.FaceSDK.Maui.IdentixiaFaceSdk` for open/execute/close, or `Identixia.Workspace.IdentixiaBridge` for the hybrid workspace calls.

The package targets `net10.0-android` and `net10.0-ios` and carries the native SDK for both. iOS apps build on a Mac with Xcode.

## Add the models to your app

The package holds no models. Put `catalog.ixm` and the licensed `.ixm` files in `models/` and add this to the app project:

```xml
<ItemGroup>
  <MauiAsset Include="models\**\*.ixm" LogicalName="identixia/models/%(RecursiveDir)%(Filename)%(Extension)" />
</ItemGroup>
```

## Models, license, and grant

This package does not contain models. Download the edition you licensed:

```
https://downloads.identixia.com/facesdk/2.0.4/models/
```

Ship `catalog.ixm`, the model files, `license.txt`, and `grant.json` with the app or server.
A license key is required to open the models.
