using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField] private Transform _transform;

    void Update()
    {
        var rotation = new Vector3(Time.deltaTime * 5f, Time.deltaTime * 11f, Time.deltaTime * 7f);
        _transform.Rotate(rotation);
    }
}
