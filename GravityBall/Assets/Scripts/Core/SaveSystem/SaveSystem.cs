using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public static class SaveSystem
{
    // Runtime Save Instance
    public static SaveData CurrentSave;

    // 32 chars = 256-bit AES key
    private static readonly string encryptionKey =
        "12345678901234567890123456789012";

    // 16 chars = 128-bit IV
    private static readonly string iv =
        "1234567890123456";

    private static string SavePath =>
        Path.Combine(Application.persistentDataPath, "save.dat");

    // AUTO INIT
    [RuntimeInitializeOnLoadMethod]
    static void Init()
    {
        CurrentSave = Load();
        Debug.Log("Init Called Save.");
    }

    // SAVE CURRENT
    public static void Save()
    {
        Save(CurrentSave);
    }

    // SAVE
    public static void Save(SaveData data)
    {
        string json = JsonUtility.ToJson(data, true);

#if UNITY_EDITOR

        // Editor = plain JSON
        File.WriteAllText(SavePath, json);

#else

        // Build = encrypted
        string encrypted = Encrypt(json);

        File.WriteAllText(SavePath, encrypted);

#endif

        Debug.Log("Saved: " + SavePath);
    }

    // LOAD
    public static SaveData Load()
    {
        // Create save if missing
        if (!File.Exists(SavePath))
        {
            Debug.Log("No save file found. Creating new save.");

            SaveData newData = new SaveData();

            Save(newData);

            return newData;
        }

        string fileData = File.ReadAllText(SavePath);

#if UNITY_EDITOR

        SaveData loadedData =
            JsonUtility.FromJson<SaveData>(fileData);

#else

        string json = Decrypt(fileData);

        SaveData loadedData =
            JsonUtility.FromJson<SaveData>(json);

#endif

        // Default values
        SaveData finalData = new SaveData();

        // Merge old save with new variables
        JsonUtility.FromJsonOverwrite(
            JsonUtility.ToJson(loadedData),
            finalData);

        // Save updated structure automatically
        Save(finalData);

        return finalData;
    }

    // ENCRYPT
    static string Encrypt(string plainText)
    {
        byte[] keyBytes =
            Encoding.UTF8.GetBytes(encryptionKey);

        byte[] ivBytes =
            Encoding.UTF8.GetBytes(iv);

        using (Aes aes = Aes.Create())
        {
            aes.Key = keyBytes;
            aes.IV = ivBytes;

            ICryptoTransform encryptor =
                aes.CreateEncryptor(aes.Key, aes.IV);

            using (MemoryStream ms =
                new MemoryStream())
            {
                using (CryptoStream cs =
                    new CryptoStream(
                        ms,
                        encryptor,
                        CryptoStreamMode.Write))
                {
                    using (StreamWriter sw =
                        new StreamWriter(cs))
                    {
                        sw.Write(plainText);
                    }
                }

                return Convert.ToBase64String(
                    ms.ToArray());
            }
        }
    }

    // DECRYPT
    static string Decrypt(string cipherText)
    {
        byte[] keyBytes =
            Encoding.UTF8.GetBytes(encryptionKey);

        byte[] ivBytes =
            Encoding.UTF8.GetBytes(iv);

        byte[] buffer =
            Convert.FromBase64String(cipherText);

        using (Aes aes = Aes.Create())
        {
            aes.Key = keyBytes;
            aes.IV = ivBytes;

            ICryptoTransform decryptor =
                aes.CreateDecryptor(aes.Key, aes.IV);

            using (MemoryStream ms =
                new MemoryStream(buffer))
            {
                using (CryptoStream cs =
                    new CryptoStream(
                        ms,
                        decryptor,
                        CryptoStreamMode.Read))
                {
                    using (StreamReader sr =
                        new StreamReader(cs))
                    {
                        return sr.ReadToEnd();
                    }
                }
            }
        }
    }

    // DELETE SAVE
    public static void DeleteSave()
    {
        if (File.Exists(SavePath))
        {
            File.Delete(SavePath);

            CurrentSave = new SaveData();

            Debug.Log("Save deleted.");
        }
    }

    // CHECK SAVE EXISTS
    public static bool SaveExists()
    {
        return File.Exists(SavePath);
    }

    // GET SAVE PATH
    public static string GetSavePath()
    {
        return SavePath;
    }
}