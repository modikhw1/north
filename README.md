# North - Unity Cloud Build Boilerplate

A ready-to-use Unity project structure optimized for Unity Cloud Build.

## Project Structure

```
north/
├── Assets/
│   ├── Editor/           # Editor scripts including Cloud Build hooks
│   ├── Scenes/           # Game scenes
│   └── Scripts/          # Game scripts
├── Packages/
│   ├── manifest.json     # Package dependencies
│   └── packages-lock.json
├── ProjectSettings/      # Unity project configuration
│   ├── ProjectVersion.txt
│   └── ...
├── .gitignore           # Unity-specific git ignores
└── README.md
```

## Unity Version

This project is configured for **Unity 2022.3.15f1 (LTS)**. Unity Cloud Build will automatically detect the version from `ProjectSettings/ProjectVersion.txt`.

## Getting Started

### Prerequisites

- Unity Hub installed
- Unity 2022.3.15f1 or later
- Git installed
- A Unity Cloud Build account

### Local Development

1. Clone this repository
2. Open Unity Hub
3. Click "Add" and select the project folder
4. Open the project with Unity 2022.3.15f1

### Setting Up Unity Cloud Build

1. **Link to Unity Cloud Services**
   - In Unity Editor, go to `Edit > Project Settings > Services`
   - Create or link to a Unity project ID
   - Enable Unity Cloud Build service

2. **Configure Build Target on Dashboard**
   - Log into [Unity Dashboard](https://cloud.unity.com/)
   - Navigate to your project's DevOps > Build Automation
   - Create a new build target:
     - **Name**: Give it a descriptive name (e.g., "iOS-Production", "Android-Dev")
     - **Platform**: Select target platform
     - **Branch**: Select the branch to build from
     - **Unity Version**: Auto-detect or specify manually

3. **Configure Cloud Build Hooks** (Optional)
   - In Advanced Options, set:
     - Pre-Export Method: `CloudBuildHelper.PreExport`
     - Post-Export Method: `CloudBuildHelper.PostExport`
   - These hooks are defined in `Assets/Editor/CloudBuildHelper.cs`

## Cloud Build Hooks

The project includes pre-configured Cloud Build hooks in `Assets/Editor/CloudBuildHelper.cs`:

### PreExport Hook

Called before Unity builds the project. Use this to:
- Set version numbers based on build number
- Modify project settings
- Enable/disable features for specific builds

### PostExport Hook

Called after the build completes. Use this to:
- Copy additional files to the build directory
- Generate build reports
- Send notifications

### Example Usage

```csharp
public static void PreExport(BuildManifestObject manifest)
{
    // Get build information
    int buildNumber = manifest.GetValue<int>("buildNumber", 0);
    string branch = manifest.GetValue<string>("scmBranch", "unknown");
    
    // Set player settings based on build info
    PlayerSettings.bundleVersion = $"1.0.{buildNumber}";
}
```

## Supported Platforms

This boilerplate supports building for:
- iOS
- Android
- Windows Standalone
- macOS Standalone
- WebGL

## Package Dependencies

The project includes common Unity packages:
- Input System (1.7.0)
- TextMeshPro (3.0.6)
- Visual Scripting (1.9.1)
- Timeline (1.7.6)
- Test Framework (1.1.33)

## Best Practices

### Version Control

- Always commit `.meta` files
- Never commit `Library/`, `Temp/`, or `Logs/` folders
- Use the provided `.gitignore` file

### Build Configuration

- Keep build settings in source control
- Use scripting define symbols for build variants
- Test locally before pushing to Cloud Build

### Performance

- Keep the project clean of unused assets
- Use asset bundles for large content
- Configure appropriate quality settings per platform

## Troubleshooting

### Build Fails on Cloud Build

1. Check that all required assets are committed
2. Verify the Unity version matches
3. Review build logs in the dashboard
4. Ensure all package dependencies are available

### Hooks Not Running

1. Verify method names are correct in Advanced Options
2. Ensure methods are `public static`
3. Check that the script is in the `Assets/Editor` folder
4. Wrap hook code in `#if UNITY_CLOUD_BUILD` directive

## Resources

- [Unity Cloud Build Documentation](https://docs.unity.com/ugs/manual/build-automation/manual/welcome)
- [Script Hooks Guide](https://docs.unity3d.com/2022.1/Documentation/Manual/UnityCloudBuildScriptHooks.html)
- [Build Configuration](https://docs.unity.com/en-us/build-automation/basic-build-configuration/overview)

## License

This boilerplate is provided as-is for use in Unity projects