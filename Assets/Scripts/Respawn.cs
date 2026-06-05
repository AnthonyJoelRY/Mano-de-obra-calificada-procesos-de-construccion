using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Respawn : MonoBehaviour
{
    // Start is called before the first frame update
    public Vector3 positionPlayer;
    void Start()
    {
        positionPlayer = gameObject.GetComponent<Transform>().position;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.R)) {
            ResetPositionObjects();
        }
    }

    public void ResetPositionObjects () {
        transform.position = new Vector3(positionPlayer.x, positionPlayer.y, positionPlayer.z);
    }
}
