using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class BrresClipRangeTests
{
    private static readonly Type Converter=typeof(CHR0ToUnityAnimConverter);
    private GameObject bone;

    [TearDown]
    public void Cleanup()
    {
        if(bone!=null)UnityEngine.Object.DestroyImmediate(bone);
    }

    private static void Set(object target,string name,object value)
    {
        target.GetType().GetField(name,BindingFlags.Public|BindingFlags.Instance).SetValue(target,value);
    }

    private AnimationClip MakeClip(int first,int last,bool sourceLoop,bool globalLoop,bool? loopOverride,bool rebase)
    {
        Type clipType=Converter.GetNestedType("Chr0Clip",BindingFlags.NonPublic);
        Type boneType=Converter.GetNestedType("Chr0Bone",BindingFlags.NonPublic);
        object source=Activator.CreateInstance(clipType,true);
        Set(source,"SourceFrames",sourceLoop?4:5);
        Set(source,"FrameCount",5);
        Set(source,"Loop",sourceLoop);
        object track=Activator.CreateInstance(boneType,true);
        Set(track,"Name","Bone");
        float[][] channels=(float[][])boneType.GetField("Channels").GetValue(track);
        channels[6]=new[] { 1f,2f,4f,8f,16f };
        channels[4]=new[] { 0f,10f,20f,30f,40f };
        ((IList)clipType.GetField("Bones").GetValue(source)).Add(track);
        bone=new GameObject("Bone");
        bone.transform.localPosition=new Vector3(10,0,0);
        var targets=new Dictionary<string,Transform>{{"Bone",bone.transform}};
        var paths=new Dictionary<string,string>{{"Bone","Bone"}};
        MethodInfo create=Converter.GetMethod("CreateClip",BindingFlags.Static|BindingFlags.NonPublic);
        return (AnimationClip)create.Invoke(null,new object[] { "test",source,targets,paths,
            60,2,globalLoop,2f,rebase,"Bone",first,last,loopOverride });
    }

    [Test]
    public void InclusiveTrimResetsTimeAndPreservesOriginalAlignedPose()
    {
        var clip=MakeClip(1,3,false,true,true,true);
        try
        {
            var curve=AnimationUtility.GetEditorCurve(clip,EditorCurveBinding.FloatCurve("Bone",typeof(Transform),"m_LocalPosition.x"));
            Assert.That(curve.Evaluate(0),Is.EqualTo(12f).Within(0.00001f));
            Assert.That(curve.Evaluate(1f/60),Is.EqualTo(16f).Within(0.00001f));
            Assert.That(curve.Evaluate(2f/60),Is.EqualTo(24f).Within(0.00001f));
            Assert.That(clip.length,Is.EqualTo(2f/60).Within(0.00001f));
            Assert.IsTrue(AnimationUtility.GetAnimationClipSettings(clip).loopTime);
        }
        finally { UnityEngine.Object.DestroyImmediate(clip); }
    }

    [TestCase(true,true,null,true)]
    [TestCase(true,false,null,false)]
    [TestCase(false,true,null,false)]
    [TestCase(true,true,false,false)]
    [TestCase(false,false,true,true)]
    public void LoopOverridesAreIndependentOfSourceAndGlobal(bool source,bool global,bool? requested,bool expected)
    {
        var clip=MakeClip(0,-1,source,global,requested,false);
        try
        {
            Assert.That(clip.length,Is.EqualTo(4f/60).Within(0.00001f));
            Assert.AreEqual(expected,AnimationUtility.GetAnimationClipSettings(clip).loopTime);
        }
        finally { UnityEngine.Object.DestroyImmediate(clip); }
    }

    [TestCase(10,0,9,0,9)]
    [TestCase(10,2,-1,2,9)]
    [TestCase(10,-5,50,0,9)]
    [TestCase(10,7,2,7,7)]
    [TestCase(1,9,-1,0,0)]
    public void RangeClampsToAvailableSource(int count,int first,int last,int expectedFirst,int expectedLast)
    {
        MethodInfo method=Converter.GetMethod("NormalizeFrameRange",BindingFlags.Static|BindingFlags.NonPublic);
        object[] args={count,first,last};
        method.Invoke(null,args);
        Assert.AreEqual(expectedFirst,args[1]);
        Assert.AreEqual(expectedLast,args[2]);
    }
}
