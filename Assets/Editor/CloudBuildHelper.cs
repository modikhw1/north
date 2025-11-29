#if UNITY_CLOUD_BUILD
using UnityEngine;

/// <summary>
/// Unity Cloud Build hook scripts for pre-export and post-export processing.
/// Configure these methods in your Unity Cloud Build target settings under "Advanced Options".
/// </summary>
public static class CloudBuildHelper
{
    /// <summary>
    /// Called before the build process begins.
    /// Use this to modify project settings, configure scenes, or perform any pre-build setup.
    /// To use: Set "Pre-Export Method Name" in Cloud Build settings to "CloudBuildHelper.PreExport"
    /// </summary>
    /// <param name="manifest">Build manifest containing build information and parameters.</param>
    public static void PreExport(UnityEngine.CloudBuild.BuildManifestObject manifest)
    {
        Debug.Log("Cloud Build: Pre-Export started");
        
        // Log build information
        Debug.Log($"Build Number: {manifest.GetValue<int>("buildNumber", 0)}");
        Debug.Log($"Branch: {manifest.GetValue<string>("scmBranch", "unknown")}");
        Debug.Log($"Commit ID: {manifest.GetValue<string>("scmCommitId", "unknown")}");
        
        // Add your custom pre-build logic here
        // Examples:
        // - Set version numbers based on build number
        // - Enable/disable features for specific builds
        // - Configure platform-specific settings
        
        Debug.Log("Cloud Build: Pre-Export completed");
    }
    
    /// <summary>
    /// Called after the build process completes.
    /// Use this to perform post-build operations like file copying, notifications, etc.
    /// To use: Set "Post-Export Method Name" in Cloud Build settings to "CloudBuildHelper.PostExport"
    /// </summary>
    /// <param name="exportPath">The path where the build was exported.</param>
    public static void PostExport(string exportPath)
    {
        Debug.Log("Cloud Build: Post-Export started");
        Debug.Log($"Build exported to: {exportPath}");
        
        // Add your custom post-build logic here
        // Examples:
        // - Copy additional files to the build directory
        // - Generate build reports
        // - Send notifications
        
        Debug.Log("Cloud Build: Post-Export completed");
    }
}
#endif
