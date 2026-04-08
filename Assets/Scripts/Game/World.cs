using GUI;
using Player;
using UnityEngine;

namespace Game
{
    public class World : MonoBehaviour
    {
        [SerializeField]
        private GameConfig config;
        [SerializeField]
        private PlayerView player;
        [SerializeField]
        private Transform ground;
        [SerializeField]
        private GameWindow gameGUI;

        private PlayerController _playerController;

        private void Awake()
        {
            _playerController = new PlayerController(player, config, ground, gameGUI);
        }

        private void FixedUpdate()
        {
            _playerController.FixedUpdate();
        }

        private void Update()
        {
            _playerController.Update();
        }


    }
}
