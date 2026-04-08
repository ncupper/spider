using System;
using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerView : MonoBehaviour
    {
        public event Action Collided;

        public Rigidbody2D Body { get; private set; }

        private void Awake()
        {
            Body = GetComponent<Rigidbody2D>();
        }

        private void OnCollisionEnter2D(Collision2D _)
        {
            Collided?.Invoke();
        }
    }
}
