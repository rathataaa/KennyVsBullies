using UnityEngine;

public class WeaponFollow : MonoBehaviour
{
    public Animator characterAnimator; // get kennys bones
    public HumanBodyBones targetBone = HumanBodyBones.RightHand; // the bone we want the gun to follow
    public Vector3 positionOffset; //moves the gun so it sits in hand
    public Vector3 rotationOffset; //rotates the gun so it sits in hand

    void Update()
    {
        if (characterAnimator != null)
        {
            Transform boneTransform = characterAnimator.GetBoneTransform(targetBone); // find the bone 
            if (boneTransform != null) // check if the bone exists, if yes, then follow it with the gun
            {
                transform.position = boneTransform.position + boneTransform.TransformDirection(positionOffset); // move the gun to the bone's position
                transform.rotation = boneTransform.rotation * Quaternion.Euler(rotationOffset); // rotate the gun to match the bone's rotation
            }
        }
    }
}