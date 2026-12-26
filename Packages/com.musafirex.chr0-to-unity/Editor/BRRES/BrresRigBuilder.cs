// Generates Unity Generic/Humanoid Avatar sub-assets from an imported NW4R bone tree.
// Editor-only. Invalid or non-humanoid models never prevent BRRES geometry from importing.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;

namespace MusafirEx.Brres
{
    internal static class BrresRigBuilder
    {
        internal const string AutoRootMotionBone = "<Auto Detect>";

        internal static Avatar Build(GameObject modelRoot, BrresNativeImporter settings,
            List<string> warnings, HashSet<string> animatedMotionBones=null)
        {
            if(settings.avatarDefinition==BrresAvatarDefinition.CopyFromOtherAvatar)
            {
                Avatar external=settings.sourceAvatar;
                if(external==null || !external.isValid)
                {
                    warnings.Add("Rig: Copy From Other Avatar requires a valid Source Avatar.");
                    return null;
                }
                if(settings.rigType==BrresRigType.Humanoid && !external.isHuman)
                {
                    warnings.Add("Rig: Source Avatar is Generic, but Humanoid was requested.");
                    return null;
                }
                if(settings.rigType==BrresRigType.Generic && external.isHuman)
                {
                    warnings.Add("Rig: Source Avatar is Humanoid, but Generic was requested.");
                    return null;
                }
                return external; // Never add an external asset as our own sub-asset.
            }

            Transform parent=modelRoot.transform.parent;
            int sibling=modelRoot.transform.GetSiblingIndex();
            Avatar result=null;
            try
            {
                // Unity requires a topmost GameObject to build a Humanoid Avatar.
                // Restore the unchanged model hierarchy immediately afterwards.
                modelRoot.transform.SetParent(null,false);
                if(settings.rigType==BrresRigType.Humanoid)
                {
                    HumanDescription human;
                    if(!TryMakeHumanDescription(modelRoot.transform,settings,warnings,out human))
                        return null;
                    result=AvatarBuilder.BuildHumanAvatar(modelRoot,human);
                    if(result==null || !result.isValid || !result.isHuman)
                    {
                        if(result!=null)UnityEngine.Object.DestroyImmediate(result);
                        warnings.Add("Rig: Unity rejected the Humanoid Avatar. Check the model rest pose, human mappings and bone orientations. Model and CHR0 assets were still imported.");
                        return null;
                    }
                }
                else
                {
                    string motion=ResolveRootMotionBone(modelRoot.transform,settings.genericRootBone,
                        animatedMotionBones,warnings);
                    result=AvatarBuilder.BuildGenericAvatar(modelRoot,motion??string.Empty);
                    if(result==null || !result.isValid)
                    {
                        if(result!=null)UnityEngine.Object.DestroyImmediate(result);
                        warnings.Add("Rig: Unity could not build a Generic Avatar for '"+modelRoot.name+"'.");
                        return null;
                    }
                }
                result.name=modelRoot.name+"_Avatar";
                return result;
            }
            catch(Exception ex)
            {
                if(result!=null)UnityEngine.Object.DestroyImmediate(result);
                warnings.Add("Rig: AvatarBuilder failed for '"+modelRoot.name+"': "+ex.Message);
                return null;
            }
            finally
            {
                modelRoot.transform.SetParent(parent,false);
                modelRoot.transform.SetSiblingIndex(sibling);
            }
        }

        // AvatarBuilder accepts names, not paths. Exclude render-only nodes and
        // reject ambiguous names (including collisions with the model/mesh names).
        internal static List<Transform> GetRootMotionBones(Transform root)
        {
            var bones=new List<Transform>();
            var counts=new Dictionary<string,int>(StringComparer.Ordinal);
            foreach(Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                int count;
                counts.TryGetValue(t.name,out count);
                counts[t.name]=count+1;
            }
            foreach(Transform t in root.GetComponentsInChildren<Transform>(true))
                if(t!=root && t.GetComponent<Renderer>()==null && counts[t.name]==1 &&
                    !string.IsNullOrEmpty(t.name) && t.name!=AutoRootMotionBone)
                    bones.Add(t);
            return bones;
        }

        // Conservative hierarchy conventions: NULL in the upper motion chain,
        // Y in older NW4R rigs, then a top-level ROOT. Never guess a limb or COG.
        internal static List<Transform> GetAutoMotionCandidates(Transform root)
        {
            List<Transform> bones=GetRootMotionBones(root);
            var candidates=new List<Transform>();
            foreach(string name in new[] { "NULL", "Y", "ROOT" })
                foreach(Transform bone in bones)
                {
                    if(!string.Equals(bone.name,name,StringComparison.OrdinalIgnoreCase) ||
                        bone.childCount==0)continue;
                    bool top=bone.parent==root;
                    bool belowRoot=bone.parent!=null && bone.parent.parent==root &&
                        string.Equals(bone.parent.name,"ROOT",StringComparison.OrdinalIgnoreCase);
                    if(top || (name!="ROOT" && belowRoot))candidates.Add(bone);
                }
            return candidates;
        }

        internal static string ResolveRootMotionBone(Transform root,string selection,
            HashSet<string> animatedMotionBones,List<string> warnings)
        {
            if(string.IsNullOrEmpty(selection))return string.Empty;
            if(selection!=AutoRootMotionBone)
            {
                foreach(Transform bone in GetRootMotionBones(root))
                    if(bone.name==selection)return bone.name;
                warnings.Add("Rig: Root Motion Bone '"+selection+
                    "' is missing or ambiguous. Choose Auto Detect, None or a unique skeleton bone.");
                return string.Empty;
            }

            List<Transform> candidates=GetAutoMotionCandidates(root);
            if(candidates.Count==0)
            {
                warnings.Add("Rig: Auto Detect found no recognized upper root-motion bone on '"+
                    root.name+"'. Root motion is undefined; select a bone manually if needed.");
                return string.Empty;
            }
            if(animatedMotionBones!=null)
            {
                var moving=candidates.FindAll(t=>animatedMotionBones.Contains(t.name));
                if(moving.Count==1)
                {
                    warnings.Add("Rig: Auto Detect selected '"+moving[0].name+
                        "' using sampled embedded CHR0 motion evidence. Verify playback.");
                    return moving[0].name;
                }
                if(moving.Count>1)
                {
                    warnings.Add("Rig: Auto Detect found multiple animated root candidates on '"+
                        root.name+"'. Select the desired Root Motion Bone manually.");
                    return string.Empty;
                }
            }
            // Do not choose between equally ranked names that vary only by case.
            if(candidates.Count>1 && string.Equals(candidates[0].name,candidates[1].name,
                StringComparison.OrdinalIgnoreCase))
            {
                warnings.Add("Rig: Auto Detect found ambiguous root-motion candidates on '"+root.name+"'.");
                return string.Empty;
            }
            warnings.Add("Rig: Auto Detect selected '"+candidates[0].name+
                "' by hierarchy convention (motion not confirmed). Verify against the animation.");
            return candidates[0].name;
        }

        private static bool TryMakeHumanDescription(Transform root,
            BrresNativeImporter s,List<string> warnings,out HumanDescription human)
        {
            human=new HumanDescription();
            var mapped=new List<HumanBone>();
            var names=new HashSet<string>(StringComparer.Ordinal);
            var missing=new List<string>();
            // HumanTrait provides the exact humanoid names expected by Unity.
            Add(mapped,names,missing,root,HumanBodyBones.Hips,s.humanHips,true);
            Add(mapped,names,missing,root,HumanBodyBones.Spine,s.humanSpine,true);
            Add(mapped,names,missing,root,HumanBodyBones.Chest,s.humanChest,false);
            Add(mapped,names,missing,root,HumanBodyBones.Neck,s.humanNeck,false);
            Add(mapped,names,missing,root,HumanBodyBones.Head,s.humanHead,true);

            Add(mapped,names,missing,root,HumanBodyBones.LeftUpperArm,s.humanLeftUpperArm,true);
            Add(mapped,names,missing,root,HumanBodyBones.LeftLowerArm,s.humanLeftLowerArm,true);
            Add(mapped,names,missing,root,HumanBodyBones.LeftHand,s.humanLeftHand,true);
            Add(mapped,names,missing,root,HumanBodyBones.RightUpperArm,s.humanRightUpperArm,true);
            Add(mapped,names,missing,root,HumanBodyBones.RightLowerArm,s.humanRightLowerArm,true);
            Add(mapped,names,missing,root,HumanBodyBones.RightHand,s.humanRightHand,true);
            Add(mapped,names,missing,root,HumanBodyBones.LeftUpperLeg,s.humanLeftUpperLeg,true);
            Add(mapped,names,missing,root,HumanBodyBones.LeftLowerLeg,s.humanLeftLowerLeg,true);
            Add(mapped,names,missing,root,HumanBodyBones.LeftFoot,s.humanLeftFoot,true);
            Add(mapped,names,missing,root,HumanBodyBones.RightUpperLeg,s.humanRightUpperLeg,true);
            Add(mapped,names,missing,root,HumanBodyBones.RightLowerLeg,s.humanRightLowerLeg,true);
            Add(mapped,names,missing,root,HumanBodyBones.RightFoot,s.humanRightFoot,true);
            Add(mapped,names,missing,root,HumanBodyBones.LeftShoulder,s.humanLeftShoulder,false);
            Add(mapped,names,missing,root,HumanBodyBones.RightShoulder,s.humanRightShoulder,false);
            if(missing.Count!=0)
            {
                warnings.Add("Rig: Humanoid missing required mappings: "+string.Join(", ",missing.ToArray()));
                return false;
            }
            var skeleton=new List<SkeletonBone>();
            // Include all ancestors as well as attachment bones. Mesh-renderer-only
            // children aren't part of the skeleton and are deliberately excluded.
            foreach(Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                if(t!=root && t.GetComponent<Renderer>()!=null)continue;
                skeleton.Add(new SkeletonBone{
                    name=t.name,position=t.localPosition,rotation=t.localRotation,scale=t.localScale
                });
            }
            human.human=mapped.ToArray();
            human.skeleton=skeleton.ToArray();
            human.upperArmTwist=0.5f;
            human.lowerArmTwist=0.5f;
            human.upperLegTwist=0.5f;
            human.lowerLegTwist=0.5f;
            human.armStretch=0.05f;
            human.legStretch=0.05f;
            human.feetSpacing=0f;
            human.hasTranslationDoF=false;
            // HumanDescription.rootMotionBoneName is not exposed by Unity 2022.3.
            // Root motion is disabled by Animator.applyRootMotion in this importer.
            return true;
        }

        private static void Add(List<HumanBone> mapped,HashSet<string> names,
            List<string> missing,Transform root,HumanBodyBones target,string bone,bool required)
        {
            if(string.IsNullOrEmpty(bone))
            {
                if(required)missing.Add(HumanTrait.BoneName[(int)target]);
                return;
            }
            Transform match=FindTransform(root,bone);
            if(match==null)
            {
                if(required)missing.Add(HumanTrait.BoneName[(int)target]+" ("+bone+")");
                return;
            }
            if(!names.Add(bone))
            {
                if(required)missing.Add("duplicate: "+bone);
                return;
            }
            var entry=new HumanBone{humanName=HumanTrait.BoneName[(int)target],boneName=match.name};
            HumanLimit limit=new HumanLimit();
            limit.useDefaultValues=true;
            entry.limit=limit;
            mapped.Add(entry);
        }

        private static Transform FindTransform(Transform root,string bone)
        {
            foreach(Transform t in root.GetComponentsInChildren<Transform>(true))
                if(string.Equals(t.name,bone,StringComparison.Ordinal))return t;
            return null;
        }
    }
}
#endif
