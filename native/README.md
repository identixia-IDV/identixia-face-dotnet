# Identixia FaceSDK native .NET binding

Server and desktop binding for the Identixia native library.

## Install

```bash
dotnet add package Identixia.FaceSDK.Native --version 2.0.3
```

Load `identixia_face` from the SDK `lib/<platform>/` folder, then call `FaceSdk.Open`, `Execute`, `Activate`, and `Close`.

## Models, license, and grant

This package does not contain models. Download the edition you licensed:

```
https://downloads.identixia.com/facesdk/2.0.3/models/
```

Ship `catalog.ixm`, the model files, `license.txt`, and `grant.json` with the app or server.
A license key is required to open the models.
