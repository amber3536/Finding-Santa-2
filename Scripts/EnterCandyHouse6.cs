using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class EnterCandyHouse6 : MonoBehaviour
{
    public CameraMovement myCamera;
    private bool relocate = false;
    public GameObject elf;
     public TextMeshProUGUI snailDialogue;
    public GameObject snail_bubble;
    private string[] snailSentences = {"Ruff. Ruff."};
    private string[] snailSentences1 = {"Make no bones about it\r\nI love a delicious bone!\r\nWould you like some candy?"};
    private int snailIndex = 0;
    private float typingSpeed = 0.01f;
    //public Animator animator;
    public Animator animator_elf;
    public EnterCandyHouse2 enterCandyHouse2;
    public bool holdingCandyCane = false;

    void Start()
    {
        // snail_bubble.SetActive(false);

        // ContentSizeFitter fitter3 = snail_bubble.GetComponent<ContentSizeFitter>();

        // fitter3.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        // fitter3.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

    }

    void OnTriggerEnter2D(Collider2D other)
    {
        myCamera.mode = CameraMode.LockedPosition;
        myCamera.LockToPosition(new Vector3(-40, 21, -10));
        relocate = true;

        // if (enterCandyHouse2.holdingBone)
        // {
        //     //animator.SetBool("Waking", true);
        //     animator_elf.SetBool("Bone", false);
        //     animator_elf.SetBool("Candy Cane", true);
        //     holdingCandyCane = true;
        //     Invoke("Wake", 2f);
        // }
        // else
        // {
        //     Invoke("firstLines", 2f);
        // }
    }



    void Update()
    {
        if (relocate && Keyboard.current.spaceKey.isPressed)
        {   
            elf.transform.position = new Vector3(33f, 25.3f, 0);
            myCamera.ResumeFollow();
            relocate = false;
            //disappearTextBubbles();
        }
    }

     private void firstLines()
    {
        StartCoroutine(TypeChefDialogue(snailSentences));
    }

    private void Wake()
    {
        StartCoroutine(TypeChefDialogue(snailSentences1));
    }
    private void disappearTextBubbles()
    {
        snail_bubble.SetActive(false);
        snailDialogue.SetCharArray(new char[] { });
    }
    private IEnumerator TypeChefDialogue(string[] sentences)
    {
        snail_bubble.SetActive(true);
        ////
        foreach (char letter in sentences[0])
        {
            snailDialogue.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
        snailIndex++;

    }
}

