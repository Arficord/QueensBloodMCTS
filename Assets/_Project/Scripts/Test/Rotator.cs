using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField] private Transform _transform;

    void Update()
    {
        var rotation = new Vector3(Time.deltaTime * 1f, Time.deltaTime * 2f, Time.deltaTime * 3f);
        _transform.Rotate(rotation);
    }
}
