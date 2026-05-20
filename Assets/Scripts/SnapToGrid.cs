using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// snaps a held objects x,y,z coordinate to the nearest tenth
/// </summary>
public class SnapToGrid : MonoBehaviour
{
    public Rigidbody held_object;

    void Update()
    {
        // if the user lets go of a held object
        if (OVRInput.GetUp(OVRInput.RawButton.LHandTrigger) || OVRInput.GetUp(OVRInput.RawButton.RHandTrigger))
        {
            StartCoroutine("Delayed");
        }
    }

    IEnumerator Delayed()
    {
        // yield for a couple frames to let OVR properly drop the object
        for (int frames = 0; frames <=2; frames++) yield return null;

        // round the new position to the nearest tenth
        Vector3 new_position = new Vector3
            (
                MathF.Round(held_object.position.x, 1),
                MathF.Round(held_object.position.y, 1),
                MathF.Round(held_object.position.z, 1)
            );
        // set the position to the new position
        held_object.position = new_position;

        // get the rotation as an euler for easier handling
        Vector3 new_euler = held_object.rotation.eulerAngles;
        // no rotation allowed from the sides
        new_euler.x = 0;
        new_euler.z = 0;
        // round to the nearest 90 degrees
        new_euler.y = MathF.Round(new_euler.y / 90.0f) * 90.0f;

        // convert euler back to quaternion 
        Quaternion new_rotation = Quaternion.Euler(new_euler);

        // set the object rotation to the new rotation
        held_object.rotation = new_rotation;
    }
}