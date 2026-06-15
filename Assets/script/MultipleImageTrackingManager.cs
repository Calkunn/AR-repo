using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class MultipleImagesTrackingManager : MonoBehaviour
{
    [SerializeField]
    private List<GameObject> prefabsToSpawn; 

    private ARTrackedImageManager trackedImageManager;
    

    private Dictionary<string, GameObject> arObjects = new Dictionary<string, GameObject>();

    private void Awake()
    {
 
        trackedImageManager = GetComponent<ARTrackedImageManager>();
    }

    private void Start()
    {
        if (trackedImageManager == null) return;

        SetupSceneElements();

 
        trackedImageManager.trackablesChanged.AddListener(OnImageTrackChanged);
    }

    private void OnDestroy()
    {
        if (trackedImageManager != null)
        {
   
            trackedImageManager.trackablesChanged.RemoveListener(OnImageTrackChanged);
        }
    }


    private void SetupSceneElements()
    {
        foreach (GameObject prefab in prefabsToSpawn)
        {
            GameObject arObject = Instantiate(prefab, Vector3.zero, Quaternion.identity);
            arObject.name = prefab.name; 
            arObject.SetActive(false);   
            
            arObjects.Add(arObject.name, arObject); 
        }
    }

  
    private void OnImageTrackChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {

        foreach (ARTrackedImage trackedImage in args.added)
        {
            UpdateTrackedImage(trackedImage);
        }

  
        foreach (ARTrackedImage trackedImage in args.updated)
        {
            UpdateTrackedImage(trackedImage);
        }

       
        foreach (var item in args.removed)
        {
            UpdateTrackedImage(item.Value);
        }
    }

   
    private void UpdateTrackedImage(ARTrackedImage trackedImage)
    {
        if (trackedImage == null) return;

      
        string imageName = trackedImage.referenceImage.name;

        if (arObjects.ContainsKey(imageName))
        {

            if (trackedImage.trackingState == TrackingState.Limited || trackedImage.trackingState == TrackingState.None)
            {
                arObjects[imageName].SetActive(false);
            }
            else 
            {
                arObjects[imageName].SetActive(true);
                arObjects[imageName].transform.position = trackedImage.transform.position; 
                arObjects[imageName].transform.rotation = trackedImage.transform.rotation; 
            }
        }
    }
}
