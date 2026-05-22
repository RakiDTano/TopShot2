using UnityEngine;
using UnityEngine.EventSystems;

public class Player : Chara , IDash
{
    [SerializeField] private Vector2 faceDirection;
    [SerializeField]private Weapon currentWpnEquiped;
    //[SerializeField] private Projectile projectilePrefab; no longer getting the prefab due to changing weapons to scriptable objects
    [SerializeField] private Transform WpnTip;
    private float ShootWpnTimr;
    [SerializeField] GameObject ExplosionParticle;
    [SerializeField] AudioSource NukeBoomSource;
    [SerializeField] AudioClip NukeBoomSound;
    private GameManager gameManager;
    



    public override void Start()
    {
        base.Start();
        health.OnHealthZero += GameOver;
        gameManager = FindAnyObjectByType<GameManager>();
    }
    private void Update()
    {
        ShootWpnTimr += Time.deltaTime;
        moveDirection.x = Input.GetAxisRaw("Horizontal");
        moveDirection.y = Input.GetAxisRaw("Vertical");

        //NEW AIM
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, -Camera.main.transform.position.z));

        faceDirection = (mousePos - transform.position).normalized;

        transform.up = faceDirection;

        //OLD AIMING
        // faceDirection = Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position;
        // transform.up = faceDirection;
        // faceDirection = faceDirection.normalized;

        // Rotate(faceDirection);

        Move();

        if (Input.GetKey(KeyCode.LeftShift))
        {
            ExecuteDash();
        }

        if (Input.GetMouseButton(0))
        {
            Attack();
        }
     
        if (Input.GetMouseButtonDown(1))
        {
            NukeIt();
        }

    }

    public void ExecuteDash()
    {
        Debug.Log("Dashing Forward");
      Rigidbody.AddForce(1.5f*moveSpeed * moveDirection); 
    }

    public override void Attack()
    {
        base.Attack();
        if (currentWpnEquiped is RangedWpn currentRangedWpn)
        {
            if (ShootWpnTimr >= currentRangedWpn.fireRate)
            {
                currentWpnEquiped.Use(WpnTip);
                ShootWpnTimr = 0;
            }
            else
            {
                ShootWpnTimr += Time.deltaTime;
            }
        }
        else
        {
            currentWpnEquiped.Use(WpnTip);
        }
    }

    public void ChangeWpn(Weapon newWpn)
    {
        currentWpnEquiped = newWpn;
    }

    private void GameOver()
    {

        Instantiate(ExplosionParticle, transform.position, Quaternion.identity);

        if (gameObject.activeInHierarchy)
        {
            FindAnyObjectByType<GameManager>().RegisterHiScore();
            FindAnyObjectByType<GameManager>().ClearAllEnemies();

            gameObject.SetActive(false);
        }


        FindAnyObjectByType<UIManager>().Invoke("GameOverScreenActivate", 2f);
    }

    private void NukeIt()
    {
        if (NukeManager.Instance == null) return;

        if (!NukeManager.Instance.TryConsumeNuke()) return;

        NukeBoomSource.PlayOneShot(NukeBoomSound);
        gameManager.NUKE();
    }


}
