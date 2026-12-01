using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Lightning : Items, IItem
{
    [SerializeField] private GameObject lightObj;
    [SerializeField] private Image lightnedHand;
    [SerializeField] private Image hand;
    [SerializeField] public Slider sldr;
    [SerializeField] private AudioSource aus;
    public static float maxFuel = 100f;
    public float fuel;
    public float fuelUse = 2f;

    string IItem.id
    {
        get => "lighting";
        set { }
    }

    string IItem.name
    {
        get => gameObject.name;
        set { }
    }

    float IItem.firstFloat
    {
        get => maxFuel;
        set
        {
            maxFuel = value;
            fuel = value;
        }
    }

    float IItem.secondFloat
    {
        get => fuelUse;
        set => fuelUse = value;
    }

    private void Start()
    {
        fuel = maxFuel;
    }
    public override void Use()
    {
        base.Use();
        // Add lightning effect logic here
        Debug.Log("Lightning activated!");
        if (fuel > 0)
        {
            aus.Play();
            lightObj.SetActive(_state);
            lightnedHand.enabled = _state;
            if (_state)
            {
                StartCoroutine(UseFuel());
            }
            else
            {
                               StopCoroutine(UseFuel());
            }
        }
    }
    public override void IEndUse()
    {
        base.IEndUse();
        // Add logic to stop lightning effect here
        Debug.Log("Lightning deactivated!");
    }
    public IEnumerator UseFuel()
    {
        while (fuel > 0 && _state)
        {
            fuel -= fuelUse;
            sldr.value = fuel / maxFuel;
            yield return new WaitForSeconds(0.2f);
        }
        lightObj.SetActive(false);
        lightnedHand.enabled = false;
    }
}
