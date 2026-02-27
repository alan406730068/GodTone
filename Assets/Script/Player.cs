using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [SerializeField] float movespeed = 5;
    GameObject currentFloor;
    [SerializeField] int health;
    [SerializeField] GameObject hpbar;
    [SerializeField] TMP_Text scoreText;
    int stair;
    float scoreTime;
    Animator anim;
    SpriteRenderer render;
    AudioSource deathsound;
    [SerializeField] GameObject restart;
    private void Start()
    {
        health = 10;
        stair = 0;
        scoreTime = 0;
        anim = GetComponent<Animator>();
        render = GetComponent<SpriteRenderer>();
        deathsound = GetComponent<AudioSource>();
    }
    private void Update()
    {
        if (Input.GetKey(KeyCode.RightArrow)|| Input.GetKey(KeyCode.D)) 
        {
            transform.Translate(movespeed * Time.deltaTime, 0,0);
            render.flipX = false;
            anim.SetBool("run", true);
        }
        else if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) 
        {
            transform.Translate(-movespeed * Time.deltaTime, 0,0);
            render.flipX = true;
           anim.SetBool("run", true);
        }
        else 
        {
            anim.SetBool("run", false);
        }
        updateScore();
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
       if(collision.gameObject.tag == "floor1") 
        {
            if (collision.contacts[0].normal == new Vector2(0.0f, 1.0f))
            {
                Debug.Log("撞到第一種階梯");
                ModifyHP(1);
                currentFloor = collision.gameObject;
                collision.gameObject.GetComponent<AudioSource>().Play();
            }
        }
       else if(collision.gameObject.tag == "floor2") 
        {
            if (collision.contacts[0].normal == new Vector2(0.0f, 1.0f))
            {
                Debug.Log("撞到第二種階梯"); 
                ModifyHP(-3);
                anim.SetTrigger("playerhurt");
                currentFloor = collision.gameObject;
                collision.gameObject.GetComponent<AudioSource>().Play();
            }
        }
        else if(collision.gameObject.tag == "ceiling") 
        {
            Debug.Log("你撞到刺了");
            ModifyHP(-3);
            anim.SetTrigger("playerhurt");
            currentFloor.GetComponent<BoxCollider2D>().enabled = false;
            collision.gameObject.GetComponent<AudioSource>().Play();
        }
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
         if (collision.gameObject.tag == "dealthline")
        {
            Debug.Log("你已經死了");
            deathsound.Play();
            Time.timeScale = 0f;
            restart.SetActive(true);
        }
    }
    void ModifyHP(int num) 
    {
        health += num;
        if (health > 10) 
        {
            health = 10;
        }
        else if(health <= 0) 
        {
            health = 0;
            deathsound.Play();
            Time.timeScale = 0f;
            restart.SetActive(true);
        }
        updateHPbar();
    }
    void updateHPbar() 
    {
        for(int i = 0; i < hpbar.transform.childCount; i++) 
        {
            if (health > i) 
            {
                hpbar.transform.GetChild(i).gameObject.SetActive(true);
            }
            else if(health <= i) 
            {
                hpbar.transform.GetChild(i).gameObject.SetActive(false);
            }
        }
    }
    void updateScore() 
    {
        scoreTime += Time.deltaTime;
        if(scoreTime > 1.5f) 
        {
            stair++;
            scoreTime = 0f;
            scoreText.text = "地下" + stair.ToString() + "層";
        }
    }
    public void replay() 
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SampleScene");
    }
}
