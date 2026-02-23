using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiscoController : WithSavableLoadableState
{
    // Start is called before the first frame update

    [SerializeField] LasersController lasersController;
    [SerializeField] CameraMovement cameraMovement;
    [SerializeField] LeverForGate doorLeft;
    [SerializeField] LeverForGate doorRight;
    [SerializeField] GameObject rewardGift;
    [SerializeField] Sprite activatedSprite;
    [SerializeField] InteractiveObject interactiveObject;
    private AudioSource audioSource;

    private Sprite initialSprite;
    private bool discoFinished;

    private void Awake()
    {
        doorLeft.enabled = false;
        doorRight.enabled = false;
        rewardGift.GetComponent<Rigidbody2D>().simulated = false;
        rewardGift.GetComponent<SpriteRenderer>().enabled = false;

        TryGetComponent(out audioSource);
        initialSprite = GetComponent<SpriteRenderer>().sprite;
        doorRight.SetActivate();
        this.enabled = false;
        discoFinished = false;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && Input.GetKey(KeyCode.F))
        {
            if(!discoFinished) this.enabled = true;
        }
    }

    private void OnEnable()
    {
        cameraMovement.isFollowing = false;
        doorRight.SetDeactivate();
        cameraMovement.nonFollowTarget = new(128.7f, 21.93f, -10);
        GetComponent<SpriteRenderer>().sprite = activatedSprite;
        interactiveObject.enabled = false;

        Invoke(nameof(TurnOnDisco), 2);
        Invoke(nameof(GiveReward), 34f);
        Invoke(nameof(TurnOffDisco), 35f);
        //Invoke(nameof(GiveReward), 3f);
    }

    private void OnDisable()
    {
        interactiveObject.enabled = true;
        GetComponent<SpriteRenderer>().sprite = initialSprite;
        TurnOffDisco();
        doorRight.SetActivate();
        CancelInvoke();
    }

    private void TurnOnDisco()
    {
        audioSource.Play();
        lasersController.SetLasersState(true);
    }


    private void TurnOffDisco()
    {
        cameraMovement.isFollowing = true;
        lasersController.SetLasersState(false);
        audioSource.Stop();
    }

    private void GiveReward()
    {
        doorRight.SetActivate();
        doorLeft.SetActivate();
        discoFinished = true;

        //GameObject newReward = Instantiate(rewardGift, rewardGift.transform.parent);
        GameObject newReward = rewardGift;
        newReward.transform.position = rewardGift.transform.position;
        newReward.GetComponent<Rigidbody2D>().simulated = true;
        newReward.transform.eulerAngles = new Vector3(0, 0, Random.Range(-5, 10));
        newReward.GetComponent<Rigidbody2D>().velocity = new(Random.Range(-1f, 0f), -4);
        newReward.GetComponent<Rigidbody2D>().angularVelocity = Random.Range(-5f, 2.5f);
        newReward.GetComponent<SpriteRenderer>().enabled = true;

        enabled = false;
    }

    protected override void SaveCurrentState()
    {
    }

    protected override void LoadSavedState()
    {
        if (!discoFinished) enabled = false;
    }
}
