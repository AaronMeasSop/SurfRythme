using UnityEngine;
using UnityEngine.InputSystem;
using StarterAssets;
using JetBrains.Annotations;

[DefaultExecutionOrder(-100)]
public class BougeDevantAuto2 : MonoBehaviour
{
    public static Key gauche = Key.J;
    public static Key droite = Key.L;
    StarterAssetsInputs input;
    void Start()
    {
        input = GetComponent<StarterAssetsInputs>();
    }
    void Update()
    {
        float x = 0;
        if (Keyboard.current[gauche].isPressed) x = x - 0.5f;
        if (Keyboard.current[droite].isPressed) x = x + 0.5f;
        input.move = new Vector2(x, 1);
        input.sprint = x != 0;
    }
}