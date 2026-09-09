#if UNITY_EDITOR
using System;
using System.IO;
using UnityEngine;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public class ThirdPartyNoticesBuild : IPostprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPostprocessBuild(BuildReport report)
    {
        string sourceFilePath = Path.Combine(Application.dataPath, "StreamingAssets", "Third Party Notices.md");
        if (!File.Exists(sourceFilePath))
        {
            throw new BuildFailedException("No se encontró el archivo 'Third Party Notices.md' en Assets/StreamingAssets. La build no puede continuar.");
        }

        string outputPath = report.summary.outputPath;
        if (string.IsNullOrEmpty(outputPath))
        {
            throw new BuildFailedException("La salida de la build está vacía. No se pudo determinar la ruta de destino del archivo de licencias.");
        }

        string buildRootPath = outputPath;
        string outputExtension = Path.GetExtension(outputPath);
        if (!string.IsNullOrEmpty(outputExtension) && !string.Equals(outputExtension, ".app", StringComparison.OrdinalIgnoreCase))
        {
            buildRootPath = Path.GetDirectoryName(outputPath);
            if (string.IsNullOrEmpty(buildRootPath))
            {
                throw new BuildFailedException("No se pudo resolver la carpeta raíz de la build para copiar 'Third Party Notices.md'.");
            }
        }

        string destinationPath = Path.Combine(buildRootPath, "Third Party Notices.md");

        try
        {
            Directory.CreateDirectory(buildRootPath);

            if (File.Exists(destinationPath))
            {
                File.SetAttributes(destinationPath, FileAttributes.Normal);
                File.Delete(destinationPath);
            }

            File.Copy(sourceFilePath, destinationPath, true);

            foreach (string nestedFile in Directory.GetFiles(buildRootPath, "Third Party Notices.md", SearchOption.AllDirectories))
            {
                if (string.Equals(nestedFile, destinationPath, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                File.SetAttributes(nestedFile, FileAttributes.Normal);
                File.Delete(nestedFile);
            }
        }
        catch (Exception e)
        {
            throw new BuildFailedException("Error al colocar 'Third Party Notices.md' en la raíz de la build: " + e.Message);
        }
    }
}
#endif
