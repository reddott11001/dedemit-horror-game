using UnityEngine;
using System.Collections.Generic;

public static class SaveSystem
{
    private const string SaveKey = "PlayerSaveData";

    [System.Serializable]
    public class LeverData
    {
        public string name;
        public bool isActive;
    }

    [System.Serializable]
    public class EnemyData
    {
        public string name;
        public float x, y, z;
        public float rotX, rotY, rotZ, rotW;
        public int health;
    }

    [System.Serializable]
    public class PlayerData
    {
        public float x, y, z;
        public float rotX, rotY, rotZ, rotW;
        public string[] invSlots;
        public int[] invCounts;
        public int health;
        public LeverData[] levers;
        public EnemyData[] enemies;
    }

    public static void SavePlayer(Transform player, Transform camera, string[] invSlots = null, int[] invCounts = null, int health = -1)
    {
        LeverController[] allLevers = GameObject.FindObjectsByType<LeverController>(FindObjectsSortMode.None);
        LeverData[] leverData = new LeverData[allLevers.Length];
        for (int i = 0; i < allLevers.Length; i++)
        {
            leverData[i] = new LeverData
            {
                name = allLevers[i].gameObject.name,
                isActive = allLevers[i].IsActive
            };
        }

        EnemyHealth[] allEnemies = GameObject.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);
        EnemyData[] enemyData = new EnemyData[allEnemies.Length];
        for (int i = 0; i < allEnemies.Length; i++)
        {
            Transform et = allEnemies[i].transform;
            enemyData[i] = new EnemyData
            {
                name = et.gameObject.name,
                x = et.position.x, y = et.position.y, z = et.position.z,
                rotX = et.rotation.x, rotY = et.rotation.y, rotZ = et.rotation.z, rotW = et.rotation.w,
                health = allEnemies[i].GetHealth()
            };
        }

        PlayerData data = new PlayerData
        {
            x = player.position.x,
            y = player.position.y,
            z = player.position.z,
            rotX = player.rotation.x,
            rotY = player.rotation.y,
            rotZ = player.rotation.z,
            rotW = player.rotation.w,
            invSlots = invSlots,
            invCounts = invCounts,
            health = health,
            levers = leverData,
            enemies = enemyData
        };

        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    public static bool LoadPlayer(Transform player, Transform camera)
    {
        if (!PlayerPrefs.HasKey(SaveKey)) return false;

        string json = PlayerPrefs.GetString(SaveKey);
        PlayerData data = JsonUtility.FromJson<PlayerData>(json);

        player.position = new Vector3(data.x, data.y, data.z);
        player.rotation = new Quaternion(data.rotX, data.rotY, data.rotZ, data.rotW);

        if (camera != null)
        {
            camera.localRotation = Quaternion.Euler(0, player.rotation.eulerAngles.y, 0);
        }

        if (data.invSlots != null && data.invCounts != null)
        {
            InventorySystem inv = InventorySystem.Instance;
            if (inv != null)
            {
                for (int i = 0; i < Mathf.Min(data.invSlots.Length, inv.slots.Length); i++)
                {
                    inv.slots[i] = data.invSlots[i] ?? "";
                    inv.slotCounts[i] = (i < data.invCounts.Length) ? data.invCounts[i] : 0;
                }
                inv.UpdateInventoryUI();
                inv.UpdateWeaponInHand();
            }
        }

        if (data.health >= 0)
        {
            HealthSystem hs = HealthSystem.Instance;
            if (hs != null)
            {
                typeof(HealthSystem).GetField("currentHealth", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                    ?.SetValue(hs, data.health);
                hs.Invoke("UpdateHearts", 0f);
            }
        }

        if (data.levers != null)
        {
            foreach (LeverData ld in data.levers)
            {
                GameObject go = GameObject.Find(ld.name);
                if (go == null) continue;
                LeverController lc = go.GetComponent<LeverController>();
                if (lc == null) continue;
                lc.RestoreState(ld.isActive);
            }
        }

        if (data.enemies != null)
        {
            foreach (EnemyData ed in data.enemies)
            {
                GameObject go = GameObject.Find(ed.name);
                if (go == null) continue;
                EnemyHealth eh = go.GetComponent<EnemyHealth>();
                if (eh == null) continue;
                eh.RestoreState(new Vector3(ed.x, ed.y, ed.z),
                    new Quaternion(ed.rotX, ed.rotY, ed.rotZ, ed.rotW), ed.health);
            }
        }

        return true;
    }

    public static bool HasSaveData()
    {
        return PlayerPrefs.HasKey(SaveKey);
    }

    public static void ClearSave()
    {
        PlayerPrefs.DeleteKey(SaveKey);
    }
}