#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;

namespace MusafirEx.Brres
{
    // Default preserves the archive-wide Copy Source Loop Settings behavior.
    public enum BrresClipLoopMode { UseGlobal=0, On=1, Off=2 }

    [Serializable]
    public sealed class BrresClipOverride
    {
        public string key;
        public int startFrame=0;
        public int endFrame=-1; // -1 follows the final decoded source frame
        public BrresClipLoopMode loopMode=BrresClipLoopMode.UseGlobal;
    }

    [Serializable]
    public sealed class BrresAnimationEntry
    {
        public string key;
        public string displayName;
        public int frameCount;
        public bool sourceLoop;
        public string error;
    }

    // Source metadata rather than imported clip length: trimming must never
    // shorten the available range shown by the Inspector on later reimports.
    public sealed class BrresAnimationManifest : ScriptableObject
    {
        public List<BrresAnimationEntry> entries=new List<BrresAnimationEntry>();
    }
}
#endif
