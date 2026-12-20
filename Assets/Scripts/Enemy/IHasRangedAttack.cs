using System;
using System.Collections.Generic;
using UnityEngine;

public interface IHasRangedAttack
{
    public void Shoot();

    public float shotOffset { get; }

    public bool hasLOS { get; }

    public bool useFirePoints { get; }
    
    public float nextTimeToFire { get; }
    
    public float minFireRate { get; }
    
    public float maxFireRate { get; }
    
    public float tooCloseRange { get; }

    public float maxDistanceFromPlayer { get; }

    public List<Transform> FirePoints { get; set; }
}