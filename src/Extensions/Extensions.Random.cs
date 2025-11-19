using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Bowmaster;
public static partial class Extensions
{
    /// <summary>
    /// Sets the seed of UnityEngine.Random to the supplied value, if "seed" is not null
    /// </summary>
    /// <param name="seed">The seed to init UnityEngine.Random with</param>
    /// <returns>The state of UnityEngine.Random before setting the seed, null if the supplied seed was null</returns>
    private static Random.State? SetRngSeed(int? seed)
    {
        if (seed == null) return null;
        
        var state = Random.state;
        Random.InitState(seed.Value);

        return state;
    }
}