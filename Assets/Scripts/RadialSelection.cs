using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;

public class RadialSelection : MonoBehaviour
{
    public OVRInput.RawButton SpawnButton;
    
    [Range(2,10)]
    public int NumberOfParts;
    public GameObject Parts;
    public Transform Canvas;
    public float AngleBetweenParts = 10;
    public Transform HandTransform;
    public TMP_Text TextInTheMiddle;

    public UnityEvent<int> OnPartSelected;

    private List<GameObject> AllSpawnedParts = new List<GameObject>();
    private int CurrentSelection = -1;

    // Update is called once per frame
    void Update()
    {
        // Allows the player to use the radial menu by holding the button and letting go of it
        if (OVRInput.GetDown(SpawnButton))
        {
            SpawnRadialPart();
        }
        if (OVRInput.Get(SpawnButton))
        {
            GetSelectedPart();
        }
        if (OVRInput.GetUp(SpawnButton))
        {
            HideAndTriggerSelected();
        }
    }

    public void HideAndTriggerSelected()
    {
        OnPartSelected.Invoke(CurrentSelection);
        Canvas.gameObject.SetActive(false);
    }
    public void GetSelectedPart()
    {
        // Works out where the players hand is relative to the canvas
        Vector3 CenterToHand = HandTransform.position - Canvas.position;
        Vector3 ProjectedHand = Vector3.ProjectOnPlane(CenterToHand, Canvas.forward);

        float Angle = Vector3.SignedAngle(Canvas.up, ProjectedHand, -Canvas.forward);
        // Gives the current selected part based on where the hand is relative to the center of the canvas, mainly the angle, also makes sure the angle is above negative
        if(Angle < 0)
        {
            Angle += 360;
        }
        CurrentSelection = (int)Angle * NumberOfParts / 360;

        Debug.Log("ANGLE " + Angle);
        Debug.Log("CURRENT SELECTION " + CurrentSelection);

        // Goes through all of the spawned parts and does stuff with the one your currently hovering over
        for(int i = 0; i < AllSpawnedParts.Count; i++)
        {
            if (i == CurrentSelection)
            {
                AllSpawnedParts[i].GetComponent<Image>().color = Color.magenta;
                AllSpawnedParts[i].transform.localScale = 1.1f * Vector3.one;
            }
            else
            {
                AllSpawnedParts[i].GetComponent<Image>().color = Color.white;
                AllSpawnedParts[i].transform.localScale = Vector3.one;
            }
        }

        // Setting the text so you know what your spawning
        if (CurrentSelection == 0)
        {
            TextInTheMiddle.text = "Straight";
        }
        if (CurrentSelection == 1)
        {
            TextInTheMiddle.text = "Turn";
        }
        if (CurrentSelection == 2)
        {
            TextInTheMiddle.text = "Ramp";
        }
        if (CurrentSelection == 3)
        {
            TextInTheMiddle.text = "Flag";
        }
        if (CurrentSelection == 4)
        {
            TextInTheMiddle.text = "Barrier";
        }
    }

    public void SpawnRadialPart()
    {
        // Spawns the canvas by the players hands to make the radial selection easier
        Canvas.gameObject.SetActive(true);
        Canvas.position = HandTransform.position;
        Canvas.rotation = HandTransform.rotation;
        
        // Checks before the parts are spawned and destroys any parts that are already there
        foreach (var item in AllSpawnedParts)
        {
            Destroy(item);
        }

        // Removes all the now non existant parts from the list so it doesnt try and interact with something that doesnt exist
        AllSpawnedParts.Clear();
        
        // Works out how many parts should spawn as well as the angle they should be spawned in to complete the radial menu
        for (int i = 0; i < NumberOfParts; i++)
        {
            float angle = -i * 360 / NumberOfParts - AngleBetweenParts / 2;
            Vector3 PartEulerAngle = new Vector3 (0,0,angle);

            GameObject SpawnedPart = Instantiate(Parts, Canvas);
            SpawnedPart.transform.position = Canvas.position;
            SpawnedPart.transform.localEulerAngles = PartEulerAngle;
            // Sets the spawned part to the fill amount to make it seperate from the other spawned parts
            SpawnedPart.GetComponent<Image>().fillAmount = (1 / (float)NumberOfParts) - (AngleBetweenParts / 360);

            // Adds the Spawned part to a list for later use
            AllSpawnedParts.Add(SpawnedPart);
        }
    }
}
