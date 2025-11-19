using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundLoop : ShootBase
{
    [SerializeField] AudioSource sound;

    protected override void Shoot()
    {
        sound.Play();
    }
}
