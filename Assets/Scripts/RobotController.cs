using UnityEngine;

public class RobotController : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float rotationSpeed = 100f;
    public float rayDistance = 2f;

    private Rigidbody robot;

    void Start()
    {
        robot = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        bool obstacleForward = Physics.Raycast(transform.position, transform.forward, rayDistance);

        bool obstacleLeft = Physics.Raycast(transform.position, -transform.right, rayDistance);

        bool obstacleRight = Physics.Raycast(transform.position, transform.right, rayDistance);

        if (obstacleForward)
        {
            if (!obstacleLeft)
            {
                RotateRobot(-1);
            }
            else if (!obstacleRight)
            {
                RotateRobot(1);
            }
            else
            {
                RotateRobot(1);
            }
        }
        else
        {
            MoveForward();
        }
    }

    void MoveForward()
    {
        Vector3 newPosition = robot.position + transform.forward * moveSpeed * Time.fixedDeltaTime;

        robot.MovePosition(newPosition);
    }

    void RotateRobot(float direction)
    {
        Quaternion rotation = Quaternion.Euler(
            0,
            direction * rotationSpeed * Time.fixedDeltaTime,
            0
        );

        robot.MoveRotation(robot.rotation * rotation);
    }
}

