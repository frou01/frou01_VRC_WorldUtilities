using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace frou01.util
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class ColliderAnimatedObjectCuller : UdonSharpBehaviour
    {
        [SerializeField] public GameObject[] AnimatedObjectsRoots;
        [HideInInspector][SerializeField]public GameObject[] cullingObjects;

        public void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<PlayerChaser>() != null)
            {
                foreach (GameObject go in cullingObjects)
                {
                    go.SetActive(true);
                }
            }
        }
        public void OnTriggerExit(Collider other)
        {
            if (other.GetComponent<PlayerChaser>() != null)
            {
                foreach (GameObject go in cullingObjects)
                {
                    go.SetActive(false);
                }
            }
        }
    }
}
