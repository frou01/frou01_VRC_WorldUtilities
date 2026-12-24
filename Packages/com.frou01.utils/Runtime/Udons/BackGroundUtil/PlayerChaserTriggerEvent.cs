
using UdonSharp;
using UnityEngine;

namespace frou01.util
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class PlayerChaserTriggerEvent : UdonSharpBehaviour
    {
        [SerializeField] UdonSharpBehaviour target;
        [SerializeField] string eventOnPlayerEnter;
        [SerializeField] string eventOnPlayerExit;

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<PlayerChaser>() && (eventOnPlayerEnter != "")) target.SendCustomEvent(eventOnPlayerEnter);
        }
        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponent<PlayerChaser>() && (eventOnPlayerExit != "")) target.SendCustomEvent(eventOnPlayerExit);
        }
    }
}