using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player I;
    public float speed = 6f, fireRate = 0.35f;
    public GameObject bulletPrefab;
    [HideInInspector] public int bulletDamage = 1;
    Vector3 face = Vector3.forward;
    float nextShot, baseFireRate;

    void Awake() { I = this; baseFireRate = fireRate; }
    void Start() { ApplyUpgrade(GameProgress.WeaponLevel); }

    public void ApplyUpgrade(int weaponLevel)
    {
        fireRate = baseFireRate * GameProgress.GetFireRateMultiplier(weaponLevel);
        bulletDamage = GameProgress.GetBulletDamage(weaponLevel);
    }

    void Update()
    {
        Game g = Game.I;
        if (g.over) { g.hint = ""; return; }

        // move (clamped to the play area)
        Vector3 d = Vector3.ClampMagnitude(new Vector3(Keys.Move.x, 0, Keys.Move.y), 1f);
        if (d.sqrMagnitude > 0.01f) { face = d.normalized; transform.rotation = Quaternion.LookRotation(face); }
        Vector3 p = transform.position + d * speed * Time.deltaTime;
        p.x = Mathf.Clamp(p.x, -14.5f, 14.5f);
        p.z = Mathf.Clamp(p.z, -10.5f, 2.2f);
        transform.position = p;

        // nearest station in range
        Station near = null; float best = 999f;
        foreach (Station s in Station.All)
        {
            Vector3 o = s.transform.position - p; o.y = 0;
            if (o.magnitude <= s.range && o.magnitude < best) { near = s; best = o.magnitude; }
        }
        g.hint = near != null ? "[E]  " + near.Prompt : "";
        if (near != null && Keys.Interact) near.Use();

        // shoot
        if (Keys.Fire && Time.time >= nextShot)
        {
            nextShot = Time.time + fireRate;
            Bullet b = Instantiate(bulletPrefab, transform.position + face * 0.9f, Quaternion.identity).GetComponent<Bullet>();
            b.dir = face;
            b.damage = bulletDamage;
        }
    }
}
