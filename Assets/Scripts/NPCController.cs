using UnityEngine;

[RequireComponent(typeof(Animator))]
public class NPCController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 1.5f;

    [Header("References")]
    public Animator animator;
    public DialogueManager dialogue;

    private CharacterController _cc;

    void Awake()
    {
        if (!animator) animator = GetComponent<Animator>();
        _cc = gameObject.GetComponent<CharacterController>();
        if (!_cc) _cc = gameObject.AddComponent<CharacterController>();
        _cc.center = new Vector3(0, 1, 0);
        _cc.height = 2.0f;
    }

    void Update()
    {
        // Simple forward/back test movement with W/S
        float v = Input.GetAxis("Vertical");
        Vector3 dir = transform.forward * v * moveSpeed;
        _cc.SimpleMove(dir);

        // Animator params
        animator.SetFloat("Speed", Mathf.Abs(v));

        // Toggle Talk with T
        if (Input.GetKeyDown(KeyCode.T))
        {
            bool talking = animator.GetBool("Talking");
            animator.SetBool("Talking", !talking);

            if (!talking && dialogue != null)
            {
                dialogue.StartConversation();
            }
        }
    }
}
