// Contributor: Michael Klein

using System;
using UnityEngine;

[Serializable]
public class CarryPose
{
    public Transform LeftHandPlacement;
    public Transform RightHandPlacement;
    public Transform FeetPlacement;
    public Quaternion ForwardRotation = Quaternion.identity;
}
