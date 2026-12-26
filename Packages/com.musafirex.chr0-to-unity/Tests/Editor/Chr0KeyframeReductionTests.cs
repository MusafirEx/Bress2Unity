// Run via Unity Test Runner (EditMode) with this package listed in manifest testables.
using System;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class Chr0KeyframeReductionTests
{
    private const int Fps = 60;
    private static AnimationCurve[] Reduce(float[][] channels, bool rotation = false, bool scale = false)
    {
        MethodInfo method = typeof(CHR0ToUnityAnimConverter).GetMethod("CreateReducedCurves",
            BindingFlags.Static | BindingFlags.NonPublic);
        Assert.NotNull(method);
        return (AnimationCurve[])method.Invoke(null, new object[] { channels, Fps, rotation, scale });
    }

    private static float[] Frames(int count, Func<int, float> value)
    {
        var result = new float[count];
        for (int i = 0; i < count; i++) result[i] = value(i);
        return result;
    }

    private static void CheckTimes(AnimationCurve[] curves, int count)
    {
        foreach (AnimationCurve curve in curves)
        {
            Assert.AreEqual(0f, curve.keys[0].time);
            Assert.AreEqual((count - 1) / (float)Fps, curve.keys[curve.length - 1].time);
            CollectionAssert.AreEqual(Array.ConvertAll(curves[0].keys, k => k.time),
                Array.ConvertAll(curve.keys, k => k.time));
        }
    }

    [Test]
    public void LinearPositionReducesToEndpoints()
    {
        float[][] data = { Frames(121, i => i * 0.01f), Frames(121, i => i * 0.001f), Frames(121, i => 3f) };
        AnimationCurve[] curves = Reduce(data);
        CheckTimes(curves, 121);
        Assert.AreEqual(2, curves[0].length);
        for (int i = 0; i < 121; i++)
            for (int c = 0; c < 3; c++)
                Assert.That(curves[c].Evaluate(i / (float)Fps), Is.EqualTo(data[c][i]).Within(0.00001f));
    }

    [Test]
    public void NonLoopHoldNeverOvershoots()
    {
        float[][] data = { Frames(121, i => Mathf.Min(i, 45) * 0.01f), Frames(121, i => 1), Frames(121, i => 0) };
        AnimationCurve[] curves = Reduce(data);
        CheckTimes(curves, 121);
        Assert.Less(curves[0].length, 121);
        for (int i = 90; i <= 240; i++)
            Assert.That(curves[0].Evaluate(i / (2f * Fps)), Is.EqualTo(data[0][45]).Within(0.00001f));
    }

    [Test]
    public void ScaleSignAndZeroAreProtected()
    {
        float[][] data = { Frames(121, i => i < 59 ? 1 : i == 59 ? 0 : -1),
            Frames(121, i => 1), Frames(121, i => 1) };
        AnimationCurve[] curves = Reduce(data, scale: true);
        CheckTimes(curves, 121);
        Assert.Less(curves[0].length, 121);
        for (int i = 0; i < 121; i++)
            Assert.That(curves[0].Evaluate(i / (float)Fps), Is.EqualTo(data[0][i]).Within(0.000001f));
        Assert.AreEqual(0f, curves[0].Evaluate(59f / Fps));
    }

    [Test]
    public void SingleFrameAndDenseMotionAreNotLost()
    {
        AnimationCurve[] single = Reduce(new[] { new[] { 1f }, new[] { 2f }, new[] { 3f } });
        CheckTimes(single, 1);
        Assert.AreEqual(1, single[0].length);
        AnimationCurve[] dense = Reduce(new[] { Frames(121, i => i % 2), Frames(121, i => 0), Frames(121, i => 0) });
        Assert.AreEqual(121, dense[0].length);
    }

    [Test]
    public void LoopEndpointAndSpikeArePreserved()
    {
        float[][] data = { Frames(121, i => i == 35 ? 1 : 0), Frames(121, i => 0), Frames(121, i => 0) };
        AnimationCurve[] curves = Reduce(data);
        CheckTimes(curves, 121);
        Assert.Less(curves[0].length, 121);
        for (int i = 0; i < 121; i++)
            Assert.That(curves[0].Evaluate(i / (float)Fps), Is.EqualTo(data[0][i]).Within(0.00001f));
    }

    [Test]
    public void MultiTurnRotationKeepsSharedKeysAndClipDuration()
    {
        const int count = 721;
        float[][] data = { Frames(count, i => 0), Frames(count, i => Mathf.Sin(i * Mathf.PI / 360f)),
            Frames(count, i => 0), Frames(count, i => Mathf.Cos(i * Mathf.PI / 360f)) };
        AnimationCurve[] curves = Reduce(data, rotation: true);
        CheckTimes(curves, count);
        Assert.Greater(curves[0].length, 2);
        Assert.Less(curves[0].length, count);
        var clip = new AnimationClip { frameRate = Fps };
        var go = new GameObject("CHR0 synthetic rotation test");
        try
        {
            var bindings = new EditorCurveBinding[4];
            for (int c = 0; c < 4; c++)
                bindings[c] = EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalRotation." + "xyzw"[c]);
            AnimationUtility.SetEditorCurves(clip, bindings, curves);
            clip.EnsureQuaternionContinuity();
            Assert.That(clip.length, Is.EqualTo((count - 1) / (float)Fps).Within(0.00001f));
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)Fps;
                double squared = 0;
                for (int c = 0; c < 4; c++)
                {
                    double delta = curves[c].Evaluate(t) - data[c][i];
                    squared += delta * delta;
                }
                Assert.LessOrEqual(squared, 1.0001e-8);
                clip.SampleAnimation(go, t);
                Assert.LessOrEqual(Quaternion.Angle(go.transform.localRotation,
                    new Quaternion(data[0][i], data[1][i], data[2][i], data[3][i])), 0.1f);
            }
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(go);
            UnityEngine.Object.DestroyImmediate(clip);
        }
    }
}
