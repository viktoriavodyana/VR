using UnityEngine;

public class Driver : MonoBehaviour
{
    [SerializeField] float moveForce = 100f;      
    [SerializeField] float steerSpeed = 120f;      // поворот
    [SerializeField] float maxSpeed = 15f;         
    
    // філди для файлів в юніті
    [SerializeField] AudioClip treeHitSound;           
    [SerializeField] AudioClip roadDrivingSound;      
    [SerializeField] AudioClip terrainDrivingSound;    
    
    private Rigidbody rb;                         
    private AudioSource treeHitAudioSource;       
    private AudioSource roadAudioSource;          
    private AudioSource terrainAudioSource;       
    
    private bool isOnRoad = false;     
    private bool isOnTerrain = false;   

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        AudioSource[] sources = GetComponents<AudioSource>();
        

        treeHitAudioSource = sources[0];   
        roadAudioSource = sources[1];     
        terrainAudioSource = sources[2];   
       
        
        if (treeHitAudioSource.clip == null && treeHitSound != null)
            treeHitAudioSource.clip = treeHitSound;   
        treeHitAudioSource.loop = false;            
        treeHitAudioSource.playOnAwake = false;        
        treeHitAudioSource.volume = 0.35f;              
        
        if (roadAudioSource.clip == null && roadDrivingSound != null)
            roadAudioSource.clip = roadDrivingSound;
        roadAudioSource.loop = true;                   
        roadAudioSource.playOnAwake = false;
        roadAudioSource.volume = 0.2f;           
        
        if (terrainAudioSource.clip == null && terrainDrivingSound != null)
            terrainAudioSource.clip = terrainDrivingSound;
        terrainAudioSource.loop = true;
        terrainAudioSource.playOnAwake = false;
        terrainAudioSource.volume = 0.1f;          
        
        // щоб вона не котилась, фізика
        if (rb != null)
        {
            rb.linearDamping = 1f;    
            rb.angularDamping = 2f;   
        }
    }

    void FixedUpdate()
    {
        if (rb == null) return;
        
        float verticalInput = Input.GetAxis("Vertical");    
        float horizontalInput = Input.GetAxis("Horizontal"); 
        
        // transform.forward щоб машина знала де її перед
        if (verticalInput != 0)
            rb.AddForce(transform.forward * verticalInput * moveForce * Time.fixedDeltaTime, ForceMode.VelocityChange);
        
        // y=0, щоб не обмежити падіння
        Vector3 horizontalVel = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        if (horizontalVel.magnitude > maxSpeed)
        {
            Vector3 limitedVel = horizontalVel.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
        }
        
        // поворот
        if (horizontalVel.magnitude > 0.1f)
            transform.Rotate(0, horizontalInput * steerSpeed * Time.fixedDeltaTime, 0);
        
        HandleDrivingSound(horizontalVel.magnitude);
    }

    void HandleDrivingSound(float speed)
    {
        if (speed > 0.5f)
        {
            if (isOnRoad && roadAudioSource.clip != null)
            {
                if (!roadAudioSource.isPlaying)
                    roadAudioSource.Play();
                if (terrainAudioSource.isPlaying)
                    terrainAudioSource.Stop();
            }
            else if (isOnTerrain && terrainAudioSource.clip != null)
            {
                if (!terrainAudioSource.isPlaying)
                    terrainAudioSource.Play();
                if (roadAudioSource.isPlaying)
                    roadAudioSource.Stop();
            }
        }
        else
        {
            if (roadAudioSource.isPlaying)
                roadAudioSource.Stop();
            if (terrainAudioSource.isPlaying)
                terrainAudioSource.Stop();
        }
    }

    void OnCollisionEnter(Collision other) 
    {
  
        bool isTree = other.gameObject.CompareTag("Tree") || 
                     (other.gameObject.CompareTag("Terrain") && other.contacts[0].point.y > transform.position.y + 0.3f);
        if (isTree && treeHitAudioSource.clip != null && !treeHitAudioSource.isPlaying)
            treeHitAudioSource.Play();
    }


    void OnCollisionStay(Collision other)
    {
        if (other.gameObject.CompareTag("Road"))
        {
            isOnRoad = true;      
            isOnTerrain = false;
        }
        else if (other.gameObject.CompareTag("Terrain"))
        {
            isOnRoad = false;
            isOnTerrain = true;   
        }
    }

    void OnCollisionExit(Collision other)
    {
        if (other.gameObject.CompareTag("Road"))
        {
            isOnRoad = false;
            roadAudioSource.Stop();
        }
        else if (other.gameObject.CompareTag("Terrain"))
        {
            isOnTerrain = false;
            terrainAudioSource.Stop();
        }
    }
}