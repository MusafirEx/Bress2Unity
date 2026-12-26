using System;
using System.Reflection;
using MusafirEx.Brres;
using NUnit.Framework;

public class BrresExternalScaleTests
{
    private static bool Read(string yaml,out float scale)
    {
        MethodInfo method=typeof(BrresNativeImporter).GetMethod("TryReadExternalScale",
            BindingFlags.Static|BindingFlags.NonPublic);
        Assert.NotNull(method);
        object[] args={yaml.Split('\n'),1f};
        bool result=(bool)method.Invoke(null,args);
        scale=(float)args[1];
        return result;
    }

    [TestCase("1",1f)]
    [TestCase("0.01",0.01f)]
    [TestCase("2.5e-2",0.025f)]
    [TestCase("0.25 # saved model scale",0.25f)]
    [TestCase("0",0.000001f)]
    [TestCase("-1",0.000001f)]
    [TestCase("100000",10000f)]
    public void SavedScaleMatchesImporterClamp(string text,float expected)
    {
        float scale;
        Assert.IsTrue(Read("fileFormatVersion: 2\nScriptedImporter:\n  unitsToMeters: "+text+"\n",out scale));
        Assert.AreEqual(expected,scale,0.0000001f);
    }

    [TestCase("ScriptedImporter:\n  unitsToMeters: NaN")]
    [TestCase("ScriptedImporter:\n  unitsToMeters: Infinity")]
    [TestCase("ScriptedImporter:\n  unitsToMeters: invalid")]
    [TestCase("ModelImporter:\n  unitsToMeters: 0.01")]
    [TestCase("ScriptedImporter:\n  nested:\n    unitsToMeters: 0.01")]
    [TestCase("ScriptedImporter:\n  otherField: 1")]
    public void MissingOrInvalidMetadataUsesUnitScale(string text)
    {
        float scale;
        Assert.IsFalse(Read(text,out scale));
        Assert.AreEqual(1f,scale);
    }
}
