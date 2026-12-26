using System;
using System.Collections.Generic;
using System.Reflection;
using MusafirEx.Brres;
using NUnit.Framework;
using UnityEngine;

public class BrresRootMotionBoneTests
{
    private GameObject model;
    private const string Auto="<Auto Detect>";

    [SetUp]
    public void Setup() { model=new GameObject("Model"); }

    [TearDown]
    public void Cleanup() { UnityEngine.Object.DestroyImmediate(model); }

    private static Transform Add(Transform parent,string name)
    {
        var go=new GameObject(name);
        go.transform.SetParent(parent,false);
        return go.transform;
    }

    private string Resolve(string setting,HashSet<string> evidence=null)
    {
        Type builder=typeof(BrresNativeImporter).Assembly.GetType("MusafirEx.Brres.BrresRigBuilder");
        Assert.NotNull(builder);
        MethodInfo method=builder.GetMethod("ResolveRootMotionBone",BindingFlags.Static|BindingFlags.NonPublic);
        Assert.NotNull(method);
        return (string)method.Invoke(null,new object[] { model.transform,setting,evidence,new List<string>() });
    }

    private void BuildRootNullCog()
    {
        Transform root=Add(model.transform,"ROOT");
        Transform motion=Add(root,"NULL");
        Add(motion,"COG");
        Add(root,"FANG");
    }

    [Test]
    public void RootNullCogSelectsNullWithoutMotionEvidence()
    {
        BuildRootNullCog();
        Assert.AreEqual("NULL",Resolve(Auto));
    }

    [Test]
    public void EmbeddedEvidenceCanChooseRootOrRejectAmbiguity()
    {
        BuildRootNullCog();
        Assert.AreEqual("ROOT",Resolve(Auto,new HashSet<string>{"ROOT"}));
        Assert.AreEqual("NULL",Resolve(Auto,new HashSet<string>{"NULL"}));
        Assert.AreEqual("",Resolve(Auto,new HashSet<string>{"ROOT","NULL"}));
    }

    [Test]
    public void ExplicitSelectionAndNoneRemainStable()
    {
        BuildRootNullCog();
        Assert.AreEqual("ROOT",Resolve("ROOT"));
        Assert.AreEqual("COG",Resolve("COG"));
        Assert.AreEqual("",Resolve(""));
        Assert.AreEqual("",Resolve("Y"));
    }

    [Test]
    public void LegacyYIsStillSupported()
    {
        Transform y=Add(model.transform,"Y");
        Add(y,"body");
        Assert.AreEqual("Y",Resolve("Y"));
        Assert.AreEqual("Y",Resolve(Auto));
    }

    [Test]
    public void MeshAndDuplicateNamesCannotBeSelected()
    {
        Transform a=Add(model.transform,"ROOT");
        Add(a,"NULL");
        Add(a,"NULL");
        Add(model.transform,"polygon").gameObject.AddComponent<MeshRenderer>();
        Assert.AreEqual("",Resolve("NULL"));
        Assert.AreEqual("",Resolve("polygon"));
        Assert.AreEqual("ROOT",Resolve(Auto));
    }

    [Test]
    public void UnknownHierarchyDoesNotGuessBodyBone()
    {
        Transform body=Add(model.transform,"COG");
        Add(body,"leg");
        Assert.AreEqual("",Resolve(Auto));
    }
}
