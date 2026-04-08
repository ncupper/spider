using UnityEngine;

namespace Game
{
    [CreateAssetMenu]
    public class GameConfig : ScriptableObject
    {
        public float playerMoveSpeed;
        public float playerJumpForce;
        public float gravity;
    }
}
