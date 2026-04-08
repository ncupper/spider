using System;
using Game;
using UnityEngine;

namespace Player
{
    public class PlayerController : IDisposable
    {
        private readonly PlayerView _view;
        private readonly Transform _transform;
        private readonly GameConfig _config;
        private readonly Transform _ground;
        private readonly int _groundLayer;
        private Quaternion _snappedRotation;
        private bool _isGrounded;
        private readonly IPlayerGUIInput _guiInput;


        public PlayerController(PlayerView view, GameConfig config, Transform ground, IPlayerGUIInput guiInput)
        {
            _view = view;
            _transform = _view.transform;
            _config = config;
            _ground = ground;
            _guiInput = guiInput;

            _isGrounded = true;
            _groundLayer = LayerMask.GetMask("Ground");
            SnapToGround();

            _view.Collided += Grounded;
            _guiInput.JumpClicked += Jump;
        }

        public void Dispose()
        {
            _view.Collided -= Grounded;
            _guiInput.JumpClicked -= Jump;
        }

        public void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            if (Input.GetKey(KeyCode.A) || _guiInput.IsLeftPressed)
            {
                _transform.position -= _config.playerMoveSpeed * dt * _transform.right;
                SnapToGround();
            }

            if (Input.GetKey(KeyCode.D) || _guiInput.IsRightPressed)
            {
                _transform.position += _config.playerMoveSpeed * dt * _transform.right;
                SnapToGround();
            }

            _transform.rotation = Quaternion.Lerp(_transform.rotation, _snappedRotation, 15 * dt);
        }

        public void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Jump();
            }
        }

        private void SnapToGround()
        {
            var playerPosition = _view.Body.position;
            var dirToGround = ((Vector2)_ground.position - playerPosition).normalized;
            var hit = Physics2D.Raycast(playerPosition + 0.01f * (Vector2)_transform.up, dirToGround,
                100, _groundLayer);

            Physics2D.gravity = _config.gravity * (hit.collider == null
                ? dirToGround
                : -hit.normal);

            _snappedRotation = _transform.rotation * Quaternion.FromToRotation(_transform.up, hit.normal);
        }

        private void Grounded()
        {
            _isGrounded = true;
        }

        private void Jump()
        {
            if (!_isGrounded)
                return;

            _view.Body.AddForce(_config.playerJumpForce * _transform.up, ForceMode2D.Impulse);
            _isGrounded = false;
        }
    }
}
