using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class MultipleImagesTrackingManager : MonoBehaviour
{
    [SerializeField]
    private List<GameObject> prefabsToSpawn; // Prefab yang akan dimunculkan [00:05:33]

    private ARTrackedImageManager trackedImageManager;
    
    // Dictionary untuk menyimpan instansi prefab terdeteksi [00:05:45]
    private Dictionary<string, GameObject> arObjects = new Dictionary<string, GameObject>();

    private void Awake()
    {
        // Mengambil referensi komponen di XR Origin [00:06:00]
        trackedImageManager = GetComponent<ARTrackedImageManager>();
    }

    private void Start()
    {
        if (trackedImageManager == null) return;

        SetupSceneElements();

        // Menambahkan listener event perubahan pelacakan [00:06:51]
        trackedImageManager.trackablesChanged.AddListener(OnImageTrackChanged);
    }

    private void OnDestroy()
    {
        if (trackedImageManager != null)
        {
            // Menghapus listener saat objek dihancurkan [00:07:02]
            trackedImageManager.trackablesChanged.RemoveListener(OnImageTrackChanged);
        }
    }

    // Menginisialisasi semua prefab yang didaftarkan [00:06:07]
    private void SetupSceneElements()
    {
        foreach (GameObject prefab in prefabsToSpawn)
        {
            GameObject arObject = Instantiate(prefab, Vector3.zero, Quaternion.identity);
            arObject.name = prefab.name; // Menyamakan nama instansi dengan nama prefab [00:06:32]
            arObject.SetActive(false);   // Disembunyikan secara default [00:06:38]
            
            arObjects.Add(arObject.name, arObject); // Dimasukkan ke dictionary [00:06:45]
        }
    }

    // Mengatur perubahan status gambar yang dilacak [00:07:10]
    private void OnImageTrackChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        // Loop untuk marker yang baru masuk cakupan kamera [00:07:18]
        foreach (ARTrackedImage trackedImage in args.added)
        {
            UpdateTrackedImage(trackedImage);
        }

        // Loop untuk pembaruan posisi marker [00:07:26]
        foreach (ARTrackedImage trackedImage in args.updated)
        {
            UpdateTrackedImage(trackedImage);
        }

        // PERBAIKAN UTAMA SESUAI VIDEO [00:07:50]: 
        // Karena args.removed mengembalikan sepasang data (KeyValuePair), kita akses .Value-nya
        foreach (var item in args.removed)
        {
            UpdateTrackedImage(item.Value);
        }
    }

    // Fungsi inti untuk mengaktifkan/menyembunyikan objek serta menyelaraskan posisi [00:07:34]
    private void UpdateTrackedImage(ARTrackedImage trackedImage)
    {
        if (trackedImage == null) return;

        // Mengambil nama referensi gambar dari marker yang terdeteksi [00:08:08]
        string imageName = trackedImage.referenceImage.name;

        if (arObjects.ContainsKey(imageName))
        {
            // Jika status pelacakan terbatas (Limited) atau hilang (None), sembunyikan prefab [00:08:00]
            if (trackedImage.trackingState == TrackingState.Limited || trackedImage.trackingState == TrackingState.None)
            {
                arObjects[imageName].SetActive(false);
            }
            else // Jika kualitas pelacakan baik, tampilkan objek dan ikuti markernya [00:08:16]
            {
                arObjects[imageName].SetActive(true);
                arObjects[imageName].transform.position = trackedImage.transform.position; // Atur posisi [00:08:22]
                arObjects[imageName].transform.rotation = trackedImage.transform.rotation; // Atur rotasi [00:08:29]
            }
        }
    }
}