# Contributing to Spatial OS Unity SDK

Thank you for considering contributing to Spatial OS! It's people like you that make Spatial OS such a great tool for the community.

## Code of Conduct

This project and everyone participating in it is governed by the [Spatial OS Code of Conduct](CODE_OF_CONDUCT.md). By participating, you are expected to uphold this code.

## How Can I Contribute?

### Reporting Bugs

Bugs are tracked as GitHub issues. When creating a bug report, please include:

- A clear description of the issue
- Steps to reproduce the bug
- Any relevant logs or screenshots
- Your environment details (Unity version, platform, AR Foundation version)

### Suggesting Enhancements

Enhancements are also tracked as GitHub issues. Please provide:

- A clear title and description
- The use case for the enhancement
- Any technical implementation ideas

### Pull Requests

1. Fork the repo and create your branch from `main`
2. If you've added code that should be tested, add tests
3. If you've changed APIs, update the documentation
4. Test in Unity Editor and on target platforms
5. Issue that pull request!

## Development Setup

### Unity Package Manager

Add to your `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.spatial-os.core": "https://github.com/spatial-os/spatial-os-unity.git"
  }
}
```

### Manual Installation

1. Clone the repo into your Unity project's `Packages` folder
2. Open Unity and let it import the package

### Project Structure

```
Runtime/
├── SpatialClient.cs          # Main API client
├── Components/               # MonoBehaviour components
├── Models/                   # Data models
└── Calibration/              # AR Foundation calibration

Editor/                       # Unity Editor tools
Tests/                        # Unit tests
```

## Style Guide

- Follow Unity's [C# Coding Conventions](https://docs.unity3d.com/Manual/ScriptingConcepts.html)
- Use XML documentation comments for public APIs
- Keep MonoBehaviours focused and modular
- Support both async/await and coroutine patterns

## License

By contributing to Spatial OS, you agree that your contributions will be licensed under its [MIT License](LICENSE).
