using UnityEngine;

public class FootstepAudio : MonoBehaviour
{
    [SerializeField] private CharacterController characterController;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] footstepClips;
    [SerializeField] private float moveThreshold = 0.1f;
    [SerializeField] private float stepInterval = 0.5f;
    [SerializeField] private float volume = 0.8f;

    private float stepTimer;

    private void Awake()
    {
        if (characterController == null)
        {
            characterController = GetComponent<CharacterController>();
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void Update()
    {
        if (characterController == null || audioSource == null || footstepClips == null || footstepClips.Length == 0)
        {
            return;
        }

        bool isMoving = characterController.velocity.magnitude > moveThreshold;

        if (isMoving && characterController.isGrounded)
        {
            stepTimer -= Time.deltaTime;

            if (stepTimer <= 0f)
            {
                PlayFootstep();
                stepTimer = stepInterval;
            }
        }
        else
        {
            stepTimer = 0f;
        }
    }

    private void PlayFootstep()
    {
        int index = Random.Range(0, footstepClips.Length);
        AudioClip clip = footstepClips[index];

        if (clip != null)
        {
            audioSource.PlayOneShot(clip, volume);
        }
    }
}