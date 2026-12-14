using Cinemachine;
using UnityEngine;

public class SwitchCamera : MonoBehaviour
{
    public static SwitchCamera instance { get; private set; }

    [Header("Cameras")]
    [SerializeField]
    private CinemachineVirtualCamera mainCam;
    [SerializeField]
    private CinemachineVirtualCamera monopolyVirtualCam;
    [SerializeField]
    private CinemachineVirtualCamera windowsVirtualCam;
    [SerializeField]
    private CinemachineVirtualCamera talkToFriendVirtualCam;
    [SerializeField]
    private CinemachineVirtualCamera talkToHiroVirtualCam;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        DialogueManager.instance.OnDialogueStarted += DialogueManager_OnDialogueStarted;
        DialogueManager.instance.OnDialogueEnded += DialogueManager_OnDialogueEnded;
    }

    private void DialogueManager_OnDialogueStarted(object sender, System.EventArgs e)
    {
        int currentDialogueSceneIdx = GameManager.instance.GetCurrentDialogueSceneIdx();
        switch (currentDialogueSceneIdx)
        {
            case (int)DialogueScene.SceneIndex.Scene_1:
                //CinemachineCamSwitch(monopolyVirtualCam);
                break;
            case (int)DialogueScene.SceneIndex.Scene_2:
                CinemachineCamSwitch(windowsVirtualCam);
                break;
            case (int)DialogueScene.SceneIndex.Scene_3:
                CinemachineCamSwitch(talkToFriendVirtualCam);
                break;
            case (int)DialogueScene.SceneIndex.Scene_4:
                CinemachineCamSwitch(talkToHiroVirtualCam);
                break;
        }
    }

    private void DialogueManager_OnDialogueEnded(object sender, System.EventArgs e)
    {
        int currentDialogueSceneIdx = GameManager.instance.GetCurrentDialogueSceneIdx();
        switch (currentDialogueSceneIdx)
        {
            case (int)DialogueScene.SceneIndex.Scene_1:
                CinemachineCamSwitch(mainCam);
                break;
            case (int)DialogueScene.SceneIndex.Scene_2:
                CinemachineCamSwitch(mainCam);
                break;
            case (int)DialogueScene.SceneIndex.Scene_3:
                CinemachineCamSwitch(mainCam);
                break;
            case (int)DialogueScene.SceneIndex.Scene_4:
                CinemachineCamSwitch(mainCam);
                break;
        }
    }

    public void CinemachineCamSwitch(CinemachineVirtualCamera targetCam)
    {
        SetAllPriority(0);
        targetCam.Priority = 10;
    }

    private void SetAllPriority(int value)
    {
        mainCam.Priority = value;
        monopolyVirtualCam.Priority = value;
        windowsVirtualCam.Priority = value;
        talkToFriendVirtualCam.Priority = value;
    }
}
