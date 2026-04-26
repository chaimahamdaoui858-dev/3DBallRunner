using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundHandler : MonoBehaviour
{
    public AudioSource win;
    public AudioSource lose;
    public AudioSource coin;
    public AudioSource bounce;

    public void Sound(string name)
    {
        if (name == "win")
        {
            win.Play();
        }
        else if (name == "lose")
        {
            lose.Play();
        }
        else if (name == "coin")
        {
            coin.Play();
        }
        else if (name == "bounce")
        {
            bounce.Play();
        }
    }
}
