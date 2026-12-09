using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    [SerializeField] private GameInstaller _gameInstaller;
    [SerializeField] private GameObject _restartBackground;
    [SerializeField] private Image _restartFill;
    [SerializeField] private float _restartDuration = 2f;

    private float _timer;
    private bool _isRestarting;
    private bool _isSubscribed;

    private void Start()
    {
        SubscribeToInput();
    }

    private void OnDisable()
    {
        UnsubscribeFromInput();
        _isRestarting = false;
    }

    private void SubscribeToInput()
    {
        if (_isSubscribed ||
            _gameInstaller == null ||
            _gameInstaller.Controls == null)
            return;

        _gameInstaller.Controls.Game.Restart.started += OnRestartStarted;
        _gameInstaller.Controls.Game.Restart.canceled += OnRestartCanceled;

        _isSubscribed = true;
    }

    private void UnsubscribeFromInput()
    {
        if (!_isSubscribed ||
            _gameInstaller == null ||
            _gameInstaller.Controls == null)
            return;

        _gameInstaller.Controls.Game.Restart.started -= OnRestartStarted;
        _gameInstaller.Controls.Game.Restart.canceled -= OnRestartCanceled;

        _isSubscribed = false;
    }

    private void Update()
    {
        if (!_isRestarting)
            return;

        _timer += Time.deltaTime;

        if (_restartFill != null)
            _restartFill.fillAmount = _timer / _restartDuration;

        if (_timer >= _restartDuration)
        {
            _isRestarting = false;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    private void OnRestartStarted(InputAction.CallbackContext context)
    {
        if (_restartBackground == null || _restartFill == null)
            return;

        _isRestarting = true;
        _timer = 0f;

        _restartFill.fillAmount = 0f;
        _restartBackground.SetActive(true);
    }

    private void OnRestartCanceled(InputAction.CallbackContext context)
    {
        _isRestarting = false;
        _timer = 0f;

        if (_restartBackground != null)
            _restartBackground.SetActive(false);

        if (_restartFill != null)
            _restartFill.fillAmount = 0f;
    }
}
