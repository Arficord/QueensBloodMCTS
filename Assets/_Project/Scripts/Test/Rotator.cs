using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField] private Transform _transform;

    void Update()
    {
        var rotation = new Vector3(Time.time * 1f, Time.time * 2f, Time.time * 3f);
        _transform.Rotate(rotation);
    }
}
