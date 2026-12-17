using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject customerPrefab, zombiePrefab;
    public Transform counter, customerStart, customerExit;
    public Transform[] seats, zombieSpawns;
    [Header("Customer Settings")]
    public float firstCustomer = 5f, customerEvery = 11f, customerPatience = 35f;
    [Range(0f, 1f)] public float coffeeChance = 0.45f, juiceChance = 0.30f;

    [Header("Zombie Settings")]
    public float firstZombie = 25f, zombieEvery = 14f, zombieMin = 6f, zombieWaveStep = 1f;
    public float zombieSpeed = 1.6f;
    public int zombieHp = 3, zombieRepDamage = 2;
    Customer[] taken;
    float ct, zt;

    void Start() { taken = new Customer[seats.Length]; ct = firstCustomer; zt = firstZombie; }

    void Update()
    {
        if (Game.I.over) return;
        if ((ct -= Time.deltaTime) <= 0f) ct = SpawnCustomer() ? customerEvery : 2f;
        if ((zt -= Time.deltaTime) <= 0f)
        {
            SpawnZombie();
            zombieEvery = Mathf.Max(zombieMin, zombieEvery - zombieWaveStep);     // waves get faster
            zt = zombieEvery;
        }
    }

    bool SpawnCustomer()
    {
        for (int i = 0; i < seats.Length; i++)
        {
            if (taken[i] != null && !taken[i].leaving) continue;      // seat busy
            Customer c = Instantiate(customerPrefab, customerStart.position, Quaternion.identity).GetComponent<Customer>();
            float r = Random.value;
            c.order = r < coffeeChance ? 0 : r < coffeeChance + juiceChance ? 1 : 2;
            c.patience = customerPatience;
            c.seat = seats[i].position; c.exit = customerExit.position;
            c.GetComponent<Renderer>().material.color = Color.HSVToRGB(Random.value, 0.35f, 0.95f);
            taken[i] = c;
            return true;
        }
        return false;
    }

    void SpawnZombie()
    {
        Transform sp = zombieSpawns[Random.Range(0, zombieSpawns.Length)];
        Zombie z = Instantiate(zombiePrefab, sp.position, Quaternion.identity).GetComponent<Zombie>();
        z.target = counter;
        z.hp = zombieHp;
        z.speed = zombieSpeed;
        z.repDamage = zombieRepDamage;
        Game.I.Say("A zombie is coming!");
    }
}
