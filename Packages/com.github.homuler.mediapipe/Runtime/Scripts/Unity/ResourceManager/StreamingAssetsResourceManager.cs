// MODIFICADO RESPECTO AL CÓDIGO ORIGINAL

// Copyright (c) 2021 homuler
//
// Use of this source code is governed by an MIT-style
// license that can be found in the LICENSE file or at
// https://opensource.org/licenses/MIT.

using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
#endif

namespace Mediapipe.Unity
{
#if UNITY_EDITOR
  public class StreamingAssetsResourceManager : IResourceManager, IPreprocessBuildWithReport
#else
  public class StreamingAssetsResourceManager : IResourceManager
#endif
  {
    private static readonly string _TAG = nameof(StreamingAssetsResourceManager);
#if UNITY_EDITOR
    private static readonly string _EditorAssetPathRoot = "Packages/com.github.homuler.mediapipe/PackageResources/MediaPipe";
    private static readonly string[] _RequiredPoseAssetNames = {
      "pose_landmarker_lite.bytes",
      "pose_landmarker_full.bytes",
      "pose_landmarker_heavy.bytes"
    };
#endif

    private static string _RelativePath;
    private static string _AssetPathRoot;
    private static string _CachePathRoot;

    public StreamingAssetsResourceManager(string path)
    {
      ResourceUtil.EnableCustomResolver();
      _RelativePath = path;
      _AssetPathRoot = Path.Combine(Application.streamingAssetsPath, _RelativePath);
      _CachePathRoot = _AssetPathRoot;

#if UNITY_EDITOR
      EnsureRequiredPoseAssetsExist();
#endif
    }

    public StreamingAssetsResourceManager() : this("") { }

#if UNITY_EDITOR
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
      EnsureRequiredPoseAssetsExist();
    }

    private static void EnsureRequiredPoseAssetsExist()
    {
      foreach (var assetName in _RequiredPoseAssetNames)
      {
        var streamingAssetPath = GetAssetPathFor(assetName);

        if (File.Exists(streamingAssetPath))
        {
          continue;
        }

        if (TryCreateStreamingAssetFromPackageResources(assetName, streamingAssetPath))
        {
          Debug.LogWarning($"[{_TAG}] Falta {assetName} en StreamingAssets durante la build. Se copia al proyecto y a la build desde los recursos del paquete en {streamingAssetPath}.");
          continue;
        }

        throw new BuildFailedException($"[{_TAG}] Error: no se encontró {assetName} en StreamingAssets y no se pudo restaurar desde los recursos del paquete. La build queda detenida.");
      }
    }
#endif

    IEnumerator IResourceManager.PrepareAssetAsync(string name, string uniqueKey, bool overwriteDestination)
    {
      var assetPath = GetAssetPathFor(name);
      if (File.Exists(assetPath))
      {
        ResourceUtil.SetAssetPath(name, assetPath);
        if (uniqueKey != name)
        {
          ResourceUtil.SetAssetPath(uniqueKey, assetPath);
        }
        yield break;
      }

#if UNITY_EDITOR
      if (TryCreateStreamingAssetFromPackageResources(name, assetPath))
      {
        ResourceUtil.SetAssetPath(name, assetPath);
        if (uniqueKey != name)
        {
          ResourceUtil.SetAssetPath(uniqueKey, assetPath);
        }
        yield break;
      }
#endif

      throw new FileNotFoundException($"{name} no se encontró en {assetPath}. Asegúrate de que el archivo esté en la carpeta de StreamingAssets.");
    }

    private IEnumerator CreateCacheFile(string assetName)
    {
      var streamingAssetPath = GetAssetPathFor(assetName);

      if (File.Exists(streamingAssetPath))
      {
        yield break;
      }

    #if UNITY_EDITOR
      if (TryCreateStreamingAssetFromPackageResources(assetName, streamingAssetPath))
      {
        yield break;
      }
    #endif

      throw new FileNotFoundException($"{assetName} no se encontró en StreamingAssets: {streamingAssetPath}");
    }

    private static string GetAssetPathFor(string assetName)
    {
      return Path.Combine(_AssetPathRoot, assetName);
    }

#if UNITY_EDITOR
    private static bool TryCreateStreamingAssetFromPackageResources(string assetName, string streamingAssetPath)
    {
      var assetPath = Path.Combine(_EditorAssetPathRoot, assetName).Replace('\\', '/');
      var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(assetPath);

      if (asset == null)
      {
        return false;
      }

      var destinationDirectory = Path.GetDirectoryName(streamingAssetPath);
      if (!string.IsNullOrEmpty(destinationDirectory) && !Directory.Exists(destinationDirectory))
      {
        Directory.CreateDirectory(destinationDirectory);
      }

      Debug.LogWarning($"[{_TAG}] Falta {assetName} en StreamingAssets durante la build. Se copia al proyecto y a la build desde los recursos del paquete en {streamingAssetPath}.");
      File.WriteAllBytes(streamingAssetPath, asset.bytes);
      ResourceUtil.SetAssetPath(assetName, streamingAssetPath);
      return true;
    }
#endif

    private static string GetCachePathFor(string assetName)
    {
      return GetAssetPathFor(assetName);
    }
  }
}
