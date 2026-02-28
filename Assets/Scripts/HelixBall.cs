using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class HelixBall : MonoBehaviour
{
    public float bounceForce = 7f;

    Rigidbody rb;
    float previousY;
    [Header("Bounce Sound")]
    public AudioSource bounceAudioSource;
    public AudioClip bounceClip;




    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        previousY = transform.position.y;


    }
    private void Update()
    {
        if (GameModeController.Instance.currentMode == GameMode.Endless)
        {
            HelixGenerator.Instance.TryGenerateNextEndlessChunk(transform.position.y);
        }
        float currentY = transform.position.y;

        var ring = GameManager.Instance.GetPassedRing(previousY, currentY);
        if (ring != null )
        {
            GameManager.Instance.AddGapScore();
            ring.Break();
        }



        previousY = currentY;
    }

    public void ResetPreviousY()
    {
        previousY = transform.position.y;
    }

    void OnCollisionEnter(Collision collision)
    {
        
        if (collision.contacts.Length > 0)
        {
            ContactPoint contact = collision.contacts[0];

            if (Vector3.Dot(contact.normal, Vector3.up) > 0.5f)
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
                rb.AddForce(Vector3.up * bounceForce, ForceMode.Impulse);

                PlayBounceSound();
            }
        }
        GameManager.Instance.ResetCombo();
       

        if (collision.collider.CompareTag("Deadly") ||
               collision.collider.transform.parent.CompareTag("Deadly"))
        {
            GameManager.Instance.GameOver();
        }

      
        if (collision.gameObject.CompareTag("Finish"))
        {
            GameManager.Instance.LevelComplete();
        }
    }
    void PlayBounceSound()
    {
        if (!bounceAudioSource || !bounceClip) return;

        bounceAudioSource.pitch = Random.Range(0.95f, 1.05f);
        bounceAudioSource.PlayOneShot(bounceClip);
    }
   

}