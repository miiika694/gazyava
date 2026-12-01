using UnityEngine;

public interface IItem
{
    public string id { get; set; } 
    public string name { get; set; }
    public float firstFloat { get; set; }
    public float secondFloat { get; set; }
}
