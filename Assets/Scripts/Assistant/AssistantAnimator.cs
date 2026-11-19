using UnityEngine;

public class AssistantAnimator : MonoBehaviour
{
    public Animator animator;

    //LaughClip

    public AnimationClip laughClip;
    //Normal Clip
    public AnimationClip normalClip;


    public void Start()
    {
        animator = GetComponent<Animator>();
        PlayNormal();
    }

    public void PlayLaugh()
    {
        animator.Play(laughClip.name);
        animator.SetBool("isLooping", false);

    }
    
    public void PlayNormal()
    {
        animator.Play(normalClip.name);
        //Play on Loop
        animator.SetBool("isLooping", true);
    }

    public void Update(){
        //Every 10 sec laugh
        if(Time.time % 3 < Time.deltaTime)
        {
            //On laugh complete go back to normal
            PlayLaugh();
            Invoke("PlayNormal", laughClip.length);
        }

    }

}