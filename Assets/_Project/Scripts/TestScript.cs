using SharedLibrary;
using UnityEngine;

public class TestScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        var newPlayer = new Player();

        newPlayer.Health = 100;

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
