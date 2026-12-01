
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    [Header("Save Settings")]
    [SerializeField]
    private string saveFileName = "quest_progress.json";

    // Data progress quest yang sedang digunakan game.
    private QuestSaveData currentData;

    public QuestSaveData CurrentData => currentData;

    // Lokasi file save di komputer pemain.
    public string SaveFilePath =>
        Path.Combine(Application.persistentDataPath, saveFileName);

    private void Awake()
    {
        // Cegah SaveManager dibuat lebih dari satu kali.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Muat progress sebelum sistem lain menggunakannya.
        LoadProgress();
    }

    public void SaveProgress()
    {
        EnsureDataExists();

        try
        {
            // Pastikan folder penyimpanan tersedia.
            string directory = Path.GetDirectoryName(SaveFilePath);

            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Ubah data quest menjadi JSON.
            string json = JsonUtility.ToJson(currentData, true);

            // Simpan JSON ke penyimpanan lokal.
            File.WriteAllText(SaveFilePath, json);

            Debug.Log("Lokasi save: " + SaveFilePath);
            Debug.Log("File ada setelah save: " + File.Exists(SaveFilePath));
            Debug.Log("Progress quest berhasil disimpan.");
        }
        catch (Exception exception)
        {
            Debug.LogError(
                "Gagal menyimpan progress quest: " + exception.Message
            );
        }
    }

    public void DeleteProgress()
    {
        try
        {
            if (File.Exists(SaveFilePath))
            {
                File.Delete(SaveFilePath);
                Debug.Log("File progress berhasil dihapus.");
            }
            else
            {
                Debug.Log("File progress tidak ditemukan.");
            }
        }
        catch (Exception exception)
        {
            Debug.LogError(
                "Gagal menghapus progress: " + exception.Message
            );

            throw;
        }
    }

    public void LoadProgress()
    {
        try
        {
            Debug.Log("Lokasi load: " + SaveFilePath);
            Debug.Log("File ditemukan saat load: " + File.Exists(SaveFilePath));
            
            // Jika belum ada file save, mulai dengan data kosong.
            if (!File.Exists(SaveFilePath))
            {
                currentData = new QuestSaveData();
                EnsureDataExists();

                Debug.Log("File save belum ada. Progress baru dimulai.");
                return;
            }

            // Baca isi file JSON.
            string json = File.ReadAllText(SaveFilePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                currentData = new QuestSaveData();
                EnsureDataExists();

                Debug.LogWarning(
                    "File save kosong. Progress sementara diinisialisasi ulang."
                );

                return;
            }

            // Ubah JSON kembali menjadi data quest.
            currentData = JsonUtility.FromJson<QuestSaveData>(json);

            EnsureDataExists();

            Debug.Log("Progress quest berhasil dimuat.");
        }
        catch (Exception exception)
        {
            // Siapkan data kosong jika file tidak dapat dibaca.
            currentData = new QuestSaveData();
            EnsureDataExists();

            Debug.LogError(
                "Gagal memuat progress quest: " + exception.Message
            );
        }
    }

    private void EnsureDataExists()
    {
        if (currentData == null)
        {
            currentData = new QuestSaveData();
        }

        if (string.IsNullOrEmpty(currentData.activeQuestID))
        {
            currentData.activeQuestID = "";
        }

        if (currentData.completedQuestIDs == null)
        {
            currentData.completedQuestIDs = new List<string>();
        }

        if (currentData.completedObjectiveIDs == null)
        {
            currentData.completedObjectiveIDs = new List<string>();
        }
    }
}
