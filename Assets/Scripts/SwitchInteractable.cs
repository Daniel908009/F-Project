using UnityEngine;

public class SwitchInteractable : Interactable
{
    [SerializeField] private Transform switchTransform;
    [SerializeField] private float offRotation;
    [SerializeField] private float onRotation;

    [SerializeField] private Material offMaterial;
    [SerializeField] private Material onMaterial;

    [SerializeField] private MeshRenderer switchRenderer;

    [SerializeField] private PowerCircuit powerCircuit;

    [SerializeField] private bool isOn = false;

    [SerializeField] private AudioSource switchSound;
    void Start()
    {
        switchTransform.localEulerAngles = new Vector3(
            switchTransform.localEulerAngles.x,
            isOn ? onRotation : offRotation,
            switchTransform.localEulerAngles.z
        );
        switchRenderer.material = isOn ? onMaterial : offMaterial;
        PowerManager.Instance.SetPower(powerCircuit, isOn);
    }

    public override void Interact()
    {
        isOn = !isOn;

        if (isOn)
        {
            //switchTransform.localRotation = Quaternion.Euler(0, onRotation, 0);
            switchTransform.localEulerAngles = new Vector3(
                switchTransform.localEulerAngles.x,
                onRotation,
                switchTransform.localEulerAngles.z
            );
            switchRenderer.material = onMaterial;
            PowerManager.Instance.SetPower(powerCircuit, true);
        }
        else
        {
            //switchTransform.localRotation = Quaternion.Euler(0, offRotation, 0);
            switchTransform.localEulerAngles = new Vector3(
                switchTransform.localEulerAngles.x,
                offRotation,
                switchTransform.localEulerAngles.z
            );
            switchRenderer.material = offMaterial;
            PowerManager.Instance.SetPower(powerCircuit, false);
        }

        switchSound.Play();
    }
    public override string GetInteractionPrompt()
    {
        return powerCircuit.ToString() + (isOn ? " (ON)" : " (OFF)");
    }
    public PowerCircuit GetPowerCircuit()
    {
        return powerCircuit;
    }
    public void SetSwitchState(bool state)
    {
        isOn = state;
        if (isOn)
        {
            //switchTransform.localRotation = Quaternion.Euler(0, onRotation, 0);
            switchTransform.localEulerAngles = new Vector3(
                switchTransform.localEulerAngles.x,
                onRotation,
                switchTransform.localEulerAngles.z
            );
            switchRenderer.material = onMaterial;
            PowerManager.Instance.SetPower(powerCircuit, true);
        }
        else
        {
            //switchTransform.localRotation = Quaternion.Euler(0, offRotation, 0);
            switchTransform.localEulerAngles = new Vector3(
                switchTransform.localEulerAngles.x,
                offRotation,
                switchTransform.localEulerAngles.z
            );
            switchRenderer.material = offMaterial;
            PowerManager.Instance.SetPower(powerCircuit, false);
        }
        switchSound.Play();
    }
}
