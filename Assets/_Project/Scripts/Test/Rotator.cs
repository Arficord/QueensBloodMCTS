using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField] private Transform _transform;

    private float _time = 0f;

    void Update()
    {
        _time += Time.deltaTime;

        var rotation = new Vector3
        (
            Time.deltaTime * 51f * Mathf.Sin(Time.deltaTime*2f + 2.13f), 
            Time.deltaTime * 71f * Mathf.Sin(Time.deltaTime*3f + 3.12f), 
            Time.deltaTime * 73f * Mathf.Sin(Time.deltaTime*4f + 7.51f)
        );
        _transform.Rotate(rotation);

        var scaleOne = 0.13f * (2f + Mathf.Sin(_time * -5f + Mathf.Abs(_transform.localPosition.x*3f)));

        _transform.localScale = new Vector3 (scaleOne, scaleOne, scaleOne);
    }
}
