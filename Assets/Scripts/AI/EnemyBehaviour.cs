using System.Collections;
using System.Numerics;
using UnityEngine;
using UnityEngine.AI;

public class EnemyBehaviour : MonoBehaviour,IItem
{
    [SerializeField] private UnityEngine.Vector3[] instancePoints;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private AudioSource aus;
    [SerializeField] private Lightning lightning;
    public float speed=0.5f;
    public static float speedCoef=1f;
    [SerializeField] private GameObject deathText;
    [SerializeField] private string enemyName = "Enemy";
    [SerializeField] private float attackTreshold;
    [SerializeField] private AudioSource aus2;
    string IItem.id
    {
        get => "enemy";
        set { }
    }

    string IItem.name
    {
        get => enemyName;
        set => enemyName = value;
    }

    float IItem.firstFloat
    {
        get => speed;
        set => speed = value;
    }

    float IItem.secondFloat
    {
        get => attackTreshold;
        set => attackTreshold = value;
    }

    private void Start()
    {
        Spawn();
    }

    public void Spawn()
    {
        agent.enabled = true;
        agent.Warp(instancePoints[Random.Range(0, instancePoints.Length)]);
        agent.SetDestination(PlayerMovement.inst.transform.position);
        StartCoroutine(MoveToPlayer());
        agent.speed = speed + speedCoef;
    }
    public IEnumerator MoveToPlayer()
    {
        while(UnityEngine.Vector3.Distance(transform.position, PlayerMovement.inst.transform.position)>1.5f )
        {
            agent.SetDestination(PlayerMovement.inst.transform.position); agent.speed = speed + speedCoef;
            aus2.volume = Mathf.Clamp01(1f - UnityEngine.Vector3.Distance(transform.position, PlayerMovement.inst.transform.position) / 10f);
            yield return new WaitForSeconds(0.1f);
        }
        aus.Play();
        StartCoroutine(Attack());
    }
    public IEnumerator Attack()
    {
        while (UnityEngine.Vector3.Distance(transform.position, PlayerMovement.inst.transform.position) > 1f)
        {
            agent.SetDestination(PlayerMovement.inst.transform.position);
            yield return new WaitForSeconds(0.1f);
        }
        if (lightning._state)
        {
            Kill();
            yield break;
        }
        else
        {
            Spawn();
        }
    }
    public void Kill()
    {
        deathText.SetActive(true);
        KeyGer.doInput = true;
        Invoke("Close", 2f);

    }
    public void Close()
    {
        Application.Quit();
    }
}
