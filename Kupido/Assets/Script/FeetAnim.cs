using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FeetAnim : MonoBehaviour
{
    public Path path;  // Ensure this is assigned in the Inspector or via script
    public GameObject feet;

    void Start()
    {
        // Assign 'path' in case it's not manually assigned in the Inspector
        if (path == null)
        {
            path = FindObjectOfType<Path>(); // Find the Path script in the scene
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (path == null || feet == null)
        {
            Debug.LogWarning("Path or feet is not assigned");
            return; // Return early if path or feet is not assigned
        }

        Animator feetAnimator = feet.GetComponent<Animator>();
        Animation feetAnimation = feet.GetComponent<Animation>();
        if (feetAnimator == null)
        {
            Debug.LogWarning("Animator not found on feet");
            return; // Return early if no Animator component is found
        }

        switch (path.currentAction)
        {
            case 1:
                feetAnimator.enabled = true;
                feetAnimation.enabled = true;
                break;
            case 2:
                feetAnimator.enabled = true;
                feetAnimation.enabled = true;// Enable the Animator
                break;
            case 3:
                feetAnimator.enabled = false;
                feetAnimation.enabled = false;// Disable the Animator
                break;
            default:
                feetAnimator.enabled = false;
                feetAnimation.enabled = false;
                break;
        }
    }
}
