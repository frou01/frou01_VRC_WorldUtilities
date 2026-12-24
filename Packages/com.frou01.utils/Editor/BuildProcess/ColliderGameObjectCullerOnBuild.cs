using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UdonSharpEditor;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRC.SDKBase.Editor.BuildPipeline;
using VRC.Udon;
using static VRC.SDKBase.Networking;

namespace frou01.util.editor
{
    public class ColliderGameObjectCullerOnBuild : IProcessSceneWithReport
    {
        public int callbackOrder => 0;  




        public void OnProcessScene(Scene scene, BuildReport report)
        {
            List<ColliderOcclusionPortal> targetCOP = new List<ColliderOcclusionPortal>();
            List<ColliderBaseLOD> targetCBL = new List<ColliderBaseLOD>();
            List<ColliderAnimatedObjectCuller> targetCACs = new List<ColliderAnimatedObjectCuller>();
            foreach (GameObject obj in scene.GetRootGameObjects())
            {
                targetCOP.AddRange(obj.GetComponentsInChildren<ColliderOcclusionPortal>(true));
                targetCBL.AddRange(obj.GetComponentsInChildren<ColliderBaseLOD>(true));
                targetCACs.AddRange(obj.GetComponentsInChildren<ColliderAnimatedObjectCuller>(true));
            }
            foreach (ColliderBaseLOD currentCBL in targetCBL)
            {
                if (currentCBL != null)
                {
                    List<GameObject> existMeshes_Near = new List<GameObject>();
                    List<GameObject> existMeshes_Dist = new List<GameObject>();
                    foreach (GameObject go in currentCBL.NearObjects)
                    {
                        if (go == null)
                        {
                            Debug.Log("ColliderLOD Near array has missing : " + GetPath(currentCBL.transform), currentCBL);
                            continue;
                        }
                        existMeshes_Near.Add(go);
                        go.SetActive(false);
                        foreach(Hierarchy_Optimizer ho in go.GetComponentsInChildren<Hierarchy_Optimizer>(true))
                        {
                            ho.forceProceed = true;
                        }
                    }
                    currentCBL.NearObjects = existMeshes_Near.ToArray();
                    foreach (GameObject go in currentCBL.DistObjects)
                    {
                        if (go == null)
                        {
                            Debug.Log("ColliderLOD Dist array has missing : " + GetPath(currentCBL.transform), currentCBL);
                            continue;
                        }
                        existMeshes_Dist.Add(go);
                        go.SetActive(true);
                        foreach (Hierarchy_Optimizer ho in go.GetComponentsInChildren<Hierarchy_Optimizer>(true))
                        {
                            ho.forceProceed = true;
                        }
                    }
                    currentCBL.DistObjects = existMeshes_Dist.ToArray();
                    foreach (GameObject go_Near in existMeshes_Near)
                    {
                        foreach (GameObject go_Dist in existMeshes_Dist)
                        {
                            if (go_Near.transform.IsChildOf(go_Dist.transform))
                            {
                                go_Near.transform.parent = go_Dist.transform.parent;
                            }
                            if (go_Dist.transform.IsChildOf(go_Near.transform))
                            {
                                go_Dist.transform.parent = go_Near.transform.parent;
                            }
                        }
                    }
                }
            }
            foreach (ColliderOcclusionPortal obj in targetCOP)
            {
                if (obj != null && obj.gameObject.activeInHierarchy)
                {
                    //Debug.Log("SetUp" + obj.name);
                    obj.GetComponent<OcclusionPortal>().open = false;
                }
            }
            foreach (ColliderAnimatedObjectCuller currentCAC in targetCACs)
            {
                if (currentCAC == null) continue;
                List<GameObject> cullingObjects = new List<GameObject>();
                foreach (GameObject root in currentCAC.AnimatedObjectsRoots)
                {
                    if (root == null)
                    {
                        Debug.LogWarning("[ColliderGameObjectCullerOnBuild] AnimatedObjectsRoots has missing : " + GetPath(currentCAC.transform), currentCAC);
                        continue;
                    }
                    // Animatorを持つノードとその祖先（rootまで）は止めない
                    HashSet<Transform> keepActive = new HashSet<Transform>();
                    foreach (Animator animator in root.GetComponentsInChildren<Animator>(true))
                    {
                        for (Transform t = animator.transform; t != null; t = t.parent)
                        {
                            if (!keepActive.Add(t) || t == root.transform) break; // 登録済みなら祖先も登録済み
                        }
                    }
                    CollectCullingObjects(root.transform, keepActive, cullingObjects);
                }
                currentCAC.cullingObjects = cullingObjects.ToArray();
            }
        }

        // keepActiveに無いノードは丸ごとculling対象にして非アクティブにし、それより下は辿らない
        // 元々非アクティブなノードは、Enterでアクティブにしてしまわないよう子孫ごと対象外にする
        private void CollectCullingObjects(Transform t, HashSet<Transform> keepActive, List<GameObject> result)
        {
            if (!t.gameObject.activeSelf) return;
            if (!keepActive.Contains(t))
            {
                result.Add(t.gameObject);
                t.gameObject.SetActive(false);
                return;
            }
            foreach (Transform child in t)
            {
                CollectCullingObjects(child, keepActive, result);
            }
        }

        private string GetPath(Transform t)
        {
            string path = t.name;
            while (t.parent)
            {
                path = t.parent.name + "/" + path;
                t = t.parent;
            }
            return path;
        }

        void Proceed(Transform parent)
        {
        }

        public bool OnBuildRequested(VRCSDKRequestedBuildType requestedBuildType)
        {
            return true;
        }
    }
}