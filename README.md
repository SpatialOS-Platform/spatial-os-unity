# 🎮 Spatial OS Unity SDK

[![License](https://img.shields.io/badge/License-MIT-green.svg)](https://opensource.org/licenses/MIT)
[![Unity](https://img.shields.io/badge/Unity-2021.3+-black.svg)](https://unity.com/)

**Unity SDK for Spatial OS** - Build AR/VR applications with persistent spatial anchors.

## Features

- 📍 **Spatial Anchors** - Create and resolve world-locked content
- 🔄 **AR Foundation Integration** - Works with ARKit and ARCore
- 👥 **Real-time Presence** - Track users in shared spaces
- 🚪 **Portals** - Navigate between spatial experiences
- 🔊 **Spatial Audio** - 3D positioned audio sources

## Installation

### Unity Package Manager (Recommended)

Add to `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.spatial-os.core": "https://github.com/spatial-os/spatial-os-unity.git"
  }
}
```

### OpenUPM

```bash
openupm add com.spatial-os.core
```

## Quick Start

```csharp
using SpatialOS;

public class MyARApp : MonoBehaviour
{
    private SpatialClient client;

    async void Start()
    {
        client = new SpatialClient("YOUR_API_KEY");
        await client.Login("user@example.com", "password");
    }

    public async void CreateAnchor(Vector3 position, Quaternion rotation)
    {
        var anchor = await client.CreateAnchor(new CreateAnchorRequest
        {
            SpaceId = "my-space",
            AnchorType = AnchorType.GPS,
            Position = position,
            Rotation = rotation,
            Payload = "my-content-id"
        });
        Debug.Log($"Created anchor: {anchor.AnchorId}");
    }
}
```

## Components

| Component | Description |
|-----------|-------------|
| `SpatialClient` | Main API client |
| `SpatialCalibration` | AR Foundation calibration |
| `PresenceManager` | Real-time user tracking |
| `PortalTrigger` | Cross-app navigation |
| `SpatialAudioSource` | 3D positioned audio |

## Requirements

- Unity 2021.3 or later
- AR Foundation 4.0+ (for AR features)

## Related Packages

- [@spatial-os/core](https://github.com/spatial-os/spatial-os-core) - Backend API
- [@spatial-os/unreal](https://github.com/spatial-os/spatial-os-unreal) - Unreal SDK

## Support

If you find Spatial OS useful, consider supporting the project:

[![Ko-fi](https://img.shields.io/badge/Ko--fi-Support%20Us-ff5e5b?logo=ko-fi&logoColor=white)](https://ko-fi.com/nirmalbrj7)
[![GitHub Sponsors](https://img.shields.io/badge/GitHub-Sponsor-ea4aaa?logo=github&logoColor=white)](https://github.com/sponsors/nirmalbrj7)

## License

MIT License - see [LICENSE](LICENSE)
