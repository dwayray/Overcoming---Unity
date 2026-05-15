using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

public class MovingPlatForm : MonoBehaviour
{
    [SerializeField] private Transform PointA;

    [SerializeField] private Transform PointB;
    [SerializeField] private float speed = 2f;
    private Vector3 target;
    private Transform player;
    void Start()
    {
        target = PointA.position;
    }


    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        if (Vector3.Distance(transform.position, target) < 0.1f)
        {
            if (target == PointA.position)
            {
                target = PointB.position;
            }
            else
            {
                target = PointA.position;
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(transform);
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (gameObject.activeInHierarchy)
            {
                collision.transform.SetParent(null);
            }
        }
    }
}
