using UnityEngine;

public class Lamp : MonoBehaviour, IInteractable
{
    [SerializeField] private Light _lampLight;
    private bool _isOn = true;
    public string InteractionPrompt => _isOn ? "Turn Off Lamp" : "Turn On Lamp";
    private void Start()
    {
        _lampLight = GetComponent<Light>();
    }
    public void Interact()
    {
        _isOn = !_isOn;
        _lampLight.enabled = _isOn;
        Debug.Log("Light switched");
    }
}
