using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChaseCamera : MonoBehaviour
{

    static public Transform player;
    [SerializeField] float distance = 10f;
    [SerializeField] float height = 5f;
    [SerializeField] Vector3 offset = new Vector3(0,1,0);
    [SerializeField] float moveSpeed = 1f;
    [SerializeField] float rotSpeed = 3f;

    /// <summary>
    /// This function is called every fixed framerate frame, if the MonoBehaviour is enabled.
    /// </summary>
    void LateUpdate()
    {
        if (!player) return;

        Vector3 lookPos = player.position   + offset;
        Vector3 relativePos = lookPos - transform.position;
        Quaternion rot = Quaternion.LookRotation(relativePos);

        // Slowly rorate the camera to the correct position
        transform.rotation = Quaternion.Slerp(transform.rotation, rot, Time.deltaTime * rotSpeed);

        Vector3 targetPos = player.position + player.up * height - player.forward * distance;

        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * moveSpeed);
    }
}
