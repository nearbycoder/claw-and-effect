using UnityEditor;
using UnityEngine;

public sealed class ArtImport:AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if(!assetPath.StartsWith("Assets/Resources/Icons/") && assetPath!="Assets/CabinetIcon.png")return;
        var t=(TextureImporter)assetImporter;
        t.textureType=TextureImporterType.Default;
        t.alphaIsTransparency=assetPath.StartsWith("Assets/Resources/Icons/");
        t.mipmapEnabled=t.alphaIsTransparency;
        t.wrapMode=TextureWrapMode.Clamp;
        t.textureCompression=TextureImporterCompression.Uncompressed;
        t.filterMode=FilterMode.Trilinear;
        t.maxTextureSize=4096;
        t.npotScale=TextureImporterNPOTScale.None;
    }
}

public sealed class MusicImport:AssetPostprocessor
{
    void OnPreprocessAudio()
    {
        if(!assetPath.StartsWith("Assets/Resources/Audio/"))return;
        bool score=assetPath.Contains("/room");
        var importer=(AudioImporter)assetImporter;
        var options=importer.defaultSampleSettings;
        options.loadType=score?AudioClipLoadType.CompressedInMemory:AudioClipLoadType.DecompressOnLoad;
        options.compressionFormat=score?AudioCompressionFormat.Vorbis:AudioCompressionFormat.PCM;
        options.quality=.55f;
        options.sampleRateSetting=AudioSampleRateSetting.PreserveSampleRate;
        importer.defaultSampleSettings=options;
    }
}
