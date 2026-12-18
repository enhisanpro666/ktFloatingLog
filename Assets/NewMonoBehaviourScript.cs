
using UnityEngine;

public class FloatingLog : MonoBehaviour
{
    public float speed = 2f;
    public float angle = 8f;

    int previous = -1;
    int current;
    float time;

    void Start()
    {
        ChooseCorner();
    }

    void Update()
    {
        time += Time.deltaTime * speed;

        if (time >= 1)
        {
            time = 0;
            ChooseCorner();
        }

        float x = 0;
        float z = 0;

        if (current == 0)
        {
            x = -angle;
            z = angle;
        }
        else if (current == 1)
        {
            x = angle;
            z = angle;
        }
        else if (current == 2)
        {
            x = -angle;
            z = -angle;
        }
        else
        {
            x = angle;
            z = -angle;
        }

        float smooth = Mathf.Sin(time * Mathf.PI / 2);

        transform.rotation = Quaternion.Euler(
            x * smooth, 0, z * smooth
        );
    }

    void ChooseCorner()
    {
        int next;

        do
        {
            next = Random.Range(0, 4);
        }
        while (next == previous);

        previous = next;
        current = next;
    }
}
