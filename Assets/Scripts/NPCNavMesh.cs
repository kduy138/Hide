using UnityEngine;
using UnityEngine.AI;

public class NPCNavMesh : MonoBehaviour
{
    private NavMeshAgent navMeshAgent;
    [SerializeField]
    private Transform destination;
    [SerializeField]
    private float moveSpeed;
    [SerializeField]
    private float arriveDistance = 1.5f;

    private bool canMove = false;
    private Animator animator;

    private void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        navMeshAgent.speed = moveSpeed;
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        DialogueManager.instance.OnDialogueStarted += DialogueManager_OnDialogueStarted;
        DialogueManager.instance.OnDialogueEnded += DialogueManager_OnDialogueEnded;
    }

    private void DialogueManager_OnDialogueEnded(object sender, System.EventArgs e)
    {
        int currentDialogueSceneIdx = GameManager.instance.GetCurrentDialogueSceneIdx();

        switch (currentDialogueSceneIdx)
        {
            case (int)DialogueScene.SceneIndex.Scene_1:
                break;
            case (int)DialogueScene.SceneIndex.Scene_2:
                break;
            case (int)DialogueScene.SceneIndex.Scene_3:
                canMove = true;
                navMeshAgent.SetDestination(destination.position);
                break;
        }
    }

    private void DialogueManager_OnDialogueStarted(object sender, System.EventArgs e)
    {
        int currentDialogueSceneIdx = GameManager.instance.GetCurrentDialogueSceneIdx();

        switch(currentDialogueSceneIdx)
        {
            case (int)DialogueScene.SceneIndex.Scene_1:
                break;
            case (int)DialogueScene.SceneIndex.Scene_2:
                break;
            case (int)DialogueScene.SceneIndex.Scene_3:
                break;
        }
    }

    private void Update()
    {
        if (!canMove) return;

        bool isMoving = navMeshAgent.velocity.sqrMagnitude > 0.3f;
        animator.SetBool("Move", isMoving);

        Vector3 pos = transform.position;
        Vector3 dest = destination.position;
        pos.y = 0f;
        dest.y = 0f;

        if ((pos - dest).sqrMagnitude <= arriveDistance * arriveDistance)
        {
            canMove = false;
            Destroy(gameObject);
        }
    }
}
