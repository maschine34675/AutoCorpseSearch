using System;
using UnityEngine;

namespace AutoCorpseSearch
{
    internal sealed class PumpHost : MonoBehaviour
    {
        public PumpHost(IntPtr pointer) : base(pointer)
        {
        }
    }
}
