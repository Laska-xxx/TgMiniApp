using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AuthUIController : MonoBehaviour
{
    [Header("Main Panels")]
    [SerializeField] private GameObject signInPanel;
    [SerializeField] private GameObject gamePanel;

    [Header("Sub Panels")]
    [SerializeField] private GameObject loginPanel;
    [SerializeField] private GameObject registerPanel;

    [Header("Navigation Buttons")]
    [SerializeField] private Button showLoginPanelButton;
    [SerializeField] private Button showRegisterPanelButton;

    [Header("Login Fields & Buttons")]
    [SerializeField] private TMP_InputField loginEmailInput;
    [SerializeField] private TMP_InputField loginPasswordInput;
    [SerializeField] private Button loginSubmitButton;

    [Header("Register Fields & Buttons")]
    [SerializeField] private TMP_InputField registerEmailInput;
    [SerializeField] private TMP_InputField registerPasswordInput;
    [SerializeField] private Button registerSubmitButton;

    [Header("Feedback")]
    [SerializeField] private TextMeshProUGUI statusText;

    private AuthService _authService;
    private Coroutine _statusTimerCoroutine;

    private void Awake()
    {
        _authService = new AuthService();

        showLoginPanelButton.onClick.AddListener(() => SwitchSubPanel(showLogin: true));
        showRegisterPanelButton.onClick.AddListener(() => SwitchSubPanel(showLogin: false));

        loginSubmitButton.onClick.AddListener(OnLoginClicked);
        registerSubmitButton.onClick.AddListener(OnRegisterClicked);

        signInPanel.SetActive(true);
        loginPanel.SetActive(false);
        registerPanel.SetActive(false);
        gamePanel.SetActive(false);

        statusText.text = string.Empty;
    }

   private void SwitchSubPanel(bool showLogin)
    {
        loginPanel.SetActive(showLogin);
        registerPanel.SetActive(!showLogin);
    }

    private async void OnRegisterClicked()
    {
        string email = registerEmailInput.text.Trim();
        string password = registerPasswordInput.text;

        var validation = CredentialValidator.Validate(email, password, isRegistering: true);
        if (!validation.IsValid)
        {
            SetStatusText(validation.ErrorMessage);
            return;
        }

        SetStatusText("Registering...");
        SetButtonsInteractable(false);

        try
        {
            var user = await _authService.RegisterWithEmailAsync(email, password);
            if (user != null) OnAuthSuccess();
        }
        catch (System.Exception ex)
        {
            SetStatusText(ex.Message);
        }
        finally
        {
            SetButtonsInteractable(true);
        }
    }

    private async void OnLoginClicked()
    {
        string email = loginEmailInput.text.Trim();
        string password = loginPasswordInput.text;

        var validation = CredentialValidator.Validate(email, password, isRegistering: false);
        if (!validation.IsValid)
        {
            SetStatusText(validation.ErrorMessage);
            return;
        }

        SetStatusText("Logging in...");
        SetButtonsInteractable(false);

        try
        {
            var user = await _authService.LoginWithEmailAsync(email, password);
            if (user != null) OnAuthSuccess();
        }
        catch (System.Exception ex)
        {
            SetStatusText(ex.Message);
        }
        finally
        {
            SetButtonsInteractable(true);
        }
    }

    private void OnAuthSuccess()
    {
        SetStatusText("Welcome!");
        gamePanel.SetActive(true);
        signInPanel.SetActive(false);
    }

    private void SetStatusText(string text)
    {
        if (_statusTimerCoroutine != null)
        {
            StopCoroutine(_statusTimerCoroutine);
        }

        statusText.text = text;

        _statusTimerCoroutine = StartCoroutine(Timer(2f, () => { statusText.text = ""; }));
    }

    private void SetButtonsInteractable(bool interactable)
    {
        loginSubmitButton.interactable = interactable;
        registerSubmitButton.interactable = interactable;
    }

    private IEnumerator Timer(float seconds, System.Action callback)
    {
        yield return new WaitForSeconds(seconds);
        callback?.Invoke();
    }
}
