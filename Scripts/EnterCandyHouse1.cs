using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class EnterCandyHouse1 : MonoBehaviour
{
    public CameraMovement myCamera;
    private bool relocate = false;
    public GameObject elf;
    public TextMeshProUGUI turtleDialogue;
    public GameObject turtle_bubble;
    private string[] turtleSentences = {"Meep. Meep."};
    private string[] turtleSentences1 = {"Yum! I have something sweet for you too...\r\na delicious turnip!"};
    private int catIndex = 0;
    private float typingSpeed = 0.01f;
    //public Animator animator;
    public Animator animator_elf;
    public EnterCandyHouse3 enterCandyHouse3;
    public bool holdingTurnip = false;

    void Start()
    {
        turtle_bubble.SetActive(false);

        ContentSizeFitter fitter3 = turtle_bubble.GetComponent<ContentSizeFitter>();

        fitter3.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        fitter3.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

    }
    void OnTriggerEnter2D(Collider2D other)
    {
        myCamera.mode = CameraMode.LockedPosition;
        myCamera.LockToPosition(new Vector3(-40f, 10.5f, -10));
        relocate = true;
        if (enterCandyHouse3.holdingCandyCane)
        {
            //animator.SetBool("Waking", true);
            animator_elf.SetBool("Candy Cane", false);
            animator_elf.SetBool("Turnip", true);
            holdingTurnip = true;
            Invoke("Wake", 2f);
        }
        else
        {
            Invoke("firstLines", 2f);
        }
    }
    // void OnTriggerExit2D(Collider2D other)
    // {
    //     relocate = false;
    // }

    void Update()
    {
        if (relocate && Keyboard.current.spaceKey.isPressed)
        {   
            elf.transform.position = new Vector3(34f, 15f, 0);
            myCamera.ResumeFollow();
            relocate = false;
            disappearTextBubbles();
        }
    }
     private void firstLines()
    {
        StartCoroutine(TypeChefDialogue(turtleSentences));
    }

    private void Wake()
    {
        StartCoroutine(TypeChefDialogue(turtleSentences1));
    }
    private void disappearTextBubbles()
    {
        turtle_bubble.SetActive(false);
        turtleDialogue.SetCharArray(new char[] { });
    }
    private IEnumerator TypeChefDialogue(string[] sentences)
    {
        turtle_bubble.SetActive(true);
        ////
        foreach (char letter in sentences[0])
        {
            turtleDialogue.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
        catIndex++;

    }
}
