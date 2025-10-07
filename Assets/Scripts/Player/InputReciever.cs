using System;
using UnityEngine;

public class InputReciever : MonoBehaviour
{
    private const KeyCode Tap = KeyCode.Space;
    private const KeyCode Shoot = KeyCode.E;

    public event Action Tapped;
    public event Action ShootButtonPressed;

    public void ReadInput()
    {
        if (Input.GetKeyDown(Tap))
            Tapped?.Invoke();

        if (Input.GetKeyDown(Shoot))
            ShootButtonPressed?.Invoke();
    }
}