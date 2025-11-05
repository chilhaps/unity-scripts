using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrappleHook : MonoBehaviour
{
    //Thank you Dani, affaxltd, and ivarovin for your work

    private LineRenderer rope;
    public List<Vector3> ropePositions { get; set; } = new List<Vector3>();
    public LayerMask notGrappleable;
    public Transform ropeOrigin, camera, player;
    private float maxDistance = 100f;
    public float minCollisionDistance = 0.1f;
    private SpringJoint joint;

    public PauseMenu pm;

    private void Awake()
    {
        ropeOrigin = gameObject.transform;
        rope = gameObject.GetComponent<LineRenderer>();
        rope.positionCount = 0;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player.gameObject.GetComponent<SpringJoint>() != null)
        {
            UpdateRope();
            DetectCollisionEnter();
            if (ropePositions.Count > 2) DetectCollisionExit();
        }

        if (Input.GetButtonDown("Grapple") && !pm.isPaused) {
            
            if (player.gameObject.GetComponent<SpringJoint>() == null)
            {
                StartGrapple();
            }
            else
            {
                EndGrapple();
            }
        }
    }

    void StartGrapple()
    {
        RaycastHit hit;
        if (Physics.Raycast(camera.position, camera.forward, out hit, maxDistance))
        {
            AddPosToRope(hit.point);
            InstantiateJoint();
        }
    }

    void EndGrapple()
    {
        Destroy(joint);
        rope.positionCount = 0;
        ropePositions.Clear();
    }

    private void InstantiateJoint()
    {
        joint = player.gameObject.AddComponent<SpringJoint>();
        joint.autoConfigureConnectedAnchor = false;
        joint.connectedAnchor = ropePositions[0];

        float distanceFromPoint = Vector3.Distance(player.position, joint.connectedAnchor);

        joint.maxDistance = 0.2f;
        joint.minDistance = 0.1f;

        joint.spring = 3f;
        joint.damper = 3.5f;
        joint.massScale = 1f;
    }

    private void UpdateJoint(Vector3 newPos)
    {
        joint.connectedAnchor = newPos;
        float distanceFromPoint = Vector3.Distance(player.position, joint.connectedAnchor);
    }

    private void AddPosToRope(Vector3 _pos)
    {
        ropePositions.Add(_pos);
        ropePositions.Add(ropeOrigin.localPosition); //Always the last pos must be the origin point of the rope
    }

    private void UpdateRope()
    {
        rope.positionCount = ropePositions.Count;
        rope.SetPositions(ropePositions.ToArray());
        rope.SetPosition(rope.positionCount - 1, ropeOrigin.position);
    }

    private void DetectCollisionEnter()
    {
        RaycastHit hit;
        if (Physics.Linecast(player.position, rope.GetPosition(ropePositions.Count - 2), out hit))
        {
            if (Mathf.Abs(Vector3.Distance(rope.GetPosition(ropePositions.Count - 2), hit.point)) > minCollisionDistance)
            {
                ropePositions.RemoveAt(ropePositions.Count - 1);
                AddPosToRope(hit.point);
                UpdateJoint(hit.point);
            }
        }
    }

    private void DetectCollisionExit()
    {
        RaycastHit hit;
        if (!Physics.Linecast(player.position, rope.GetPosition(ropePositions.Count - 3), out hit))
        {
            ropePositions.RemoveAt(ropePositions.Count - 2);
            UpdateJoint(hit.point);
        }
    }
}
