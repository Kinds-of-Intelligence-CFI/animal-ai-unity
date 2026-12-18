using UnityEngine;

namespace Operations
{
    /// <summary>
    /// Spawn and despawn an object at a given location
    /// </summary>
    public class ToggleObject : Operation
    {
        public YAMLDefs.Item spawnable;
        public bool objectInitiallyPresent;
        public bool spawnAndForget = false;
        public delegate void OnRewardSpawned(GameObject reward);
        public static event OnRewardSpawned RewardSpawned;
        private GameObject spawnedObject = null;

        public override void initialise(AttachedObjectDetails attachedObjectDetails)
        {
            base.initialise(attachedObjectDetails);

            if (objectInitiallyPresent) {
                TrainingArena trainingArena = FindAnyObjectByType<TrainingArena>();
                if (!spawnAndForget) {
                    spawnedObject = trainingArena.AddNewItemToArena(spawnable);
                }
            }
        }

        public override void execute(TrainingAgent triggeringAgent)
        {
            if (spawnedObject == null)
            {
                spawnObject();
                return;
            }

            despawnObject();
        }

        private void spawnObject()
        {
            Debug.Log($"Spawning object: {spawnable.name} at position {spawnable.positions}");
            TrainingArena trainingArena = FindAnyObjectByType<TrainingArena>();

            GameObject current_spawnedObject = trainingArena.AddNewItemToArena(spawnable);
            if (!spawnAndForget) {
                spawnedObject = current_spawnedObject;
            }

            // TODO: Is there a better place for this object-specific behaviour?
            if (current_spawnedObject != null && current_spawnedObject.name.Contains("Goal"))
            {
                if (string.IsNullOrEmpty(attachedObjectDetails.ID)) {
                    Debug.LogWarning("Spawn Object Operation attached object details not initialised: spawn details will not be logged in the CSV");
                }
                Vector3 spawnerPos = SpawnerPosition();
                string rewardType = current_spawnedObject.name.Replace("(Clone)", "");
                string idLabel = attachedObjectDetails.obj is TriggerVolume ? "TriggerZoneID" : "SpawnerButtonID";
                string spawnerInfo =
                    $"{idLabel}:{attachedObjectDetails.ID}, Position:{spawnerPos.x},{spawnerPos.y},{spawnerPos.z}, RewardType:{rewardType}";
                Debug.Log($"Logging SpawnerButton Info: {spawnerInfo}");
                // A spawned reward is an arena-wide event, so every agent's log records it
                foreach (TrainingAgent agent in trainingArena.Agents)
                {
                    agent.RecordSpawnerInfo(spawnerInfo);
                }

                RewardSpawned?.Invoke(current_spawnedObject);
            }
        }

        /// <summary>
        /// The position logged for the object this operation is attached to. A zone carried by an agent
        /// moves with it, so its position is read when the object is spawned.
        /// </summary>
        private Vector3 SpawnerPosition()
        {
            if (attachedObjectDetails.obj is TriggerVolume volume && volume.Owner != null)
            {
                return volume.transform.position;
            }
            return attachedObjectDetails.location;
        }

        private void despawnObject()
        {
            Debug.Log($"Despawning object: {spawnedObject.name} at position {spawnedObject.transform.position}");
            GameObject.Destroy(spawnedObject);
            spawnedObject = null;
        }
    }
}
