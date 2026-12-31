using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System;
using System.Security.Cryptography;
using System.Text;

[System.Serializable]
public struct StaticObjectData
{
    public GameObject prefab;
    public string saveID;
}
[System.Serializable]
public struct StaticObjectSaveData
{
    public string saveID_;
    public float chunkX_;
    public float chunkY_;
    public Faction faction_;
    public Vector3 localPositionInChunk_;
    public Quaternion rotationInChunk_;
    public string name_;
}
[System.Serializable]
public class StaticObjectDataList
{
    public List<StaticObjectSaveData> objects = new List<StaticObjectSaveData>();
}
public class StaticObjectLoader : MonoBehaviour
{

    [SerializeField] private StaticObjectData[] staticObjects;
    private string encryptionPassword = "IDKPassword";

    private const int IvSize = 16;
    private string worldFolder;

    public static StaticObjectLoader Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        worldFolder = Path.Combine(Application.streamingAssetsPath, "WorldStaticObjects");

        if (!Directory.Exists(worldFolder))
        {
            Directory.CreateDirectory(worldFolder);
        }
    }

    private string GetChunkPath(int x, int y)
    {
        return Path.Combine(worldFolder, $"Chunk_{x}_{y}.dat");
    }

    private static byte[] GenerateKey(string password)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            return sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        }
    }

    private byte[] EncryptJson(string json)
    {
        using (Aes aes = Aes.Create())
        {
            aes.KeySize = 256;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            aes.Key = GenerateKey(encryptionPassword);
            aes.GenerateIV();

            using (ICryptoTransform encryptor = aes.CreateEncryptor())
            {
                byte[] plainBytes = Encoding.UTF8.GetBytes(json);
                byte[] cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

                byte[] output = new byte[IvSize + cipherBytes.Length];
                Buffer.BlockCopy(aes.IV, 0, output, 0, IvSize);
                Buffer.BlockCopy(cipherBytes, 0, output, IvSize, cipherBytes.Length);
                return output;
            }
        }
    }

    private string DecryptJson(byte[] encryptedData)
    {
        if (encryptedData == null || encryptedData.Length <= IvSize)
        {
            return null;
        }

        try
        {
            using (Aes aes = Aes.Create())
            {
                aes.KeySize = 256;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = GenerateKey(encryptionPassword);

                byte[] iv = new byte[IvSize];
                Buffer.BlockCopy(encryptedData, 0, iv, 0, IvSize);
                aes.IV = iv;

                int cipherLength = encryptedData.Length - IvSize;
                byte[] cipherBytes = new byte[cipherLength];
                Buffer.BlockCopy(encryptedData, IvSize, cipherBytes, 0, cipherLength);

                using (ICryptoTransform decryptor = aes.CreateDecryptor())
                {
                    byte[] plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
                    return Encoding.UTF8.GetString(plainBytes);
                }
            }
        }
        catch (CryptographicException)
        {
            return null;
        }
    }

    public void SaveStaticObjectToChunk(float chunkX, float chunkY, string saveID, Faction faction, Vector3 localPositionInChunk, Quaternion rotationInChunk, string name)
    {
        string path = GetChunkPath((int)chunkX, (int)chunkY);
        StaticObjectDataList data = new StaticObjectDataList();

        if (File.Exists(path))
        {
            data = JsonUtility.FromJson<StaticObjectDataList>(DecryptJson(File.ReadAllBytes(path)));
        }
        else
        {
            // Allow worlds saved before encryption to be migrated when they are next updated.
            string legacyPath = Path.Combine(worldFolder, $"Chunk_{(int)chunkX}_{(int)chunkY}.json");
            if (File.Exists(legacyPath))
            {
                data = JsonUtility.FromJson<StaticObjectDataList>(File.ReadAllText(legacyPath));
            }
        }

        if (data == null)
        {
            data = new StaticObjectDataList();
        }
        if (data.objects == null)
        {
            data.objects = new List<StaticObjectSaveData>();
        }

        data.objects.Add(new StaticObjectSaveData
        {
            saveID_ = saveID,
            chunkX_ = chunkX,
            chunkY_ = chunkY,
            faction_ = faction,
            localPositionInChunk_ = localPositionInChunk,
            rotationInChunk_ = rotationInChunk,
            name_ = name
        });

        try
        {
            string jsonOutput = JsonUtility.ToJson(data, true);
            File.WriteAllBytes(path, EncryptJson(jsonOutput));
            //Debug.Log($"Saved static object with saveID {saveID} to encrypted chunk ({chunkX}, {chunkY})");
        }
        catch (Exception exception)
        {
            Debug.LogError($"Failed to encrypt/write static-object chunk ({chunkX}, {chunkY}): {exception.Message}");
        }
    }
    public StaticObjectDataList LoadStaticObjectsFromChunkDataReturn(float chunkX, float chunkY)
    {

        string path = GetChunkPath((int)chunkX, (int)chunkY);
        string json = null;

        //Debug.Log($"Loading static objects from chunk ({chunkX}, {chunkY}) at path: {path}");
        if (File.Exists(path))
        {
            json = DecryptJson(File.ReadAllBytes(path));
            if (json == null)
            {
                Debug.LogError($"Failed to decrypt static-object chunk ({chunkX}, {chunkY}). Check the encryption password.");
                return null;
            }
        }
        else
        {
            // Read legacy unencrypted files once, so existing worlds remain compatible.
            string legacyPath = Path.Combine(worldFolder, $"Chunk_{(int)chunkX}_{(int)chunkY}.json");
            if (File.Exists(legacyPath))
            {
                json = File.ReadAllText(legacyPath);
            }
        }

        if (json == null)
        {
            return null;
        }

        StaticObjectDataList data = JsonUtility.FromJson<StaticObjectDataList>(json);
        return data;
    }

    public void LoadStaticObjectsFromChunk(float chunkX, float chunkY, GameObject parent)
    {
        StaticObjectDataList data = LoadStaticObjectsFromChunkDataReturn(chunkX, chunkY);
        if (data == null || data.objects == null)
        {
            return;
        }

        foreach (var objData in data.objects)
        {
            StaticObjectData staticObjData = System.Array.Find(staticObjects, obj => obj.saveID == objData.saveID_);
            if (staticObjData.prefab != null)
            {
                GameObject obj = Instantiate(staticObjData.prefab, parent.transform);
                obj.transform.SetParent(parent.transform, false);
                obj.transform.localPosition = objData.localPositionInChunk_;
                obj.transform.localRotation = objData.rotationInChunk_;
                obj.name = objData.name_;
                StaticObject staticObjComponent = obj.GetComponent<StaticObject>();
                if (staticObjComponent != null)
                {
                    staticObjComponent.SetFaction(objData.faction_);
                    BuildingManager.Instance.AddBuilding(staticObjComponent);
                }
            }
            else
            {
                Debug.LogWarning($"Prefab with saveID {objData.saveID_} not found.");
            }
        }
    }
}
