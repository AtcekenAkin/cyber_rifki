using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]

public class PlayerController : MonoBehaviour
{
    [Header("Soru Sistemi")]
    public ChoiceUIController soruSistemi; 

    int gemCount = 0;
    int peopleCount = 0;
    
    [Header("Hareket Ayarlari")]
    public float maxSpeed = 4.5f;
    public float jumpHeight = 7.0f;
    public float gravityScale = 1.5f;
   
    bool facingRight = true;
    float moveDirection = 0;
    bool isGrounded = true;
    Rigidbody2D r2d;
    CapsuleCollider2D mainCollider;
    Transform t;

    [Header("SadPlayer Ayarlari")]
    public Sprite newSprite;
    public AudioSource audioSourceDiamond;
    public AudioSource audioSourcePeople;

    [Header("UI Referanslari")]
    public Text diamondUICount;
    public Text peopleUICount;
    public GameObject winPanel; // Bitiş ekranı paneli gg wp falan yaz

    void Start()
    {
        t = transform;
        r2d = GetComponent<Rigidbody2D>();
        mainCollider = GetComponent<CapsuleCollider2D>();
        r2d.freezeRotation = true;
        r2d.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        r2d.gravityScale = gravityScale;
        facingRight = t.localScale.x > 0;

        // Oyun başlarken bitiş paneli kapalı yap sonradan açılacak
        if (winPanel != null) winPanel.SetActive(false);
    }

    void Update()
    {
        moveDirection = Input.GetAxisRaw("Horizontal"); 

        if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow)) && isGrounded)
        {
            r2d.velocity = new Vector2(r2d.velocity.x, jumpHeight);
        }

        if (moveDirection != 0)
        {
            if (moveDirection > 0 && !facingRight)
            {
                facingRight = true;
                t.localScale = new Vector3(Mathf.Abs(t.localScale.x), t.localScale.y, 1);
            }
            else if (moveDirection < 0 && facingRight)
            {
                facingRight = false;
                t.localScale = new Vector3(-Mathf.Abs(t.localScale.x), t.localScale.y, 1);
            }
        }
    }

    void FixedUpdate()
    {
        Bounds colliderBounds = mainCollider.bounds;
        float colliderRadius = mainCollider.size.x * 0.4f * Mathf.Abs(transform.localScale.x);
        Vector3 groundCheckPos = colliderBounds.min + new Vector3(colliderBounds.size.x * 0.5f, colliderRadius * 0.9f, 0);
        
        Collider2D[] colliders = Physics2D.OverlapCircleAll(groundCheckPos, colliderRadius);
        isGrounded = false;
        foreach (var c in colliders)
        {
            if (c != mainCollider) { isGrounded = true; break; }
        }

        r2d.velocity = new Vector2(moveDirection * maxSpeed, r2d.velocity.y);
    }
    
    void OnTriggerEnter2D(Collider2D col) 
    {        
        // Elmaslar
        if (col.gameObject.tag == "diamond") 
        {
            gemCount++;
            if(audioSourceDiamond) audioSourceDiamond.Play();
            UpdateUI();
            Destroy(col.gameObject);
        }

        //SadPlayer 
        if (col.gameObject.tag == "sad" && gemCount > 0) 
        {
            col.gameObject.GetComponent<SpriteRenderer>().sprite = newSprite;
            if(audioSourcePeople) audioSourcePeople.Play();
            gemCount--;
            peopleCount++;
            UpdateUI();         
            col.gameObject.tag = "happy";

            SoruKutusu soru = col.gameObject.GetComponent<SoruKutusu>();
            if (soru != null && soruSistemi != null) 
            {
                soruSistemi.PaneliAc(soru);
            }
        }

        //Bitiş 
        if (col.gameObject.tag == "end")
        {
            if (winPanel != null)
            {
                winPanel.SetActive(true);
                Time.timeScale = 0f; 
        }
    }

    void UpdateUI()
    {
        if(diamondUICount) diamondUICount.text = gemCount.ToString();
        if(peopleUICount) peopleUICount.text = peopleCount.ToString();
    }
}}