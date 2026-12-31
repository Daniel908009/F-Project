using UnityEngine;
using UnityEngine.UI;

public class InteractableUIButton : Interactable
{
    private Button button;
    private AudioSource audioSource;
    private void Awake()
    {
        button = GetComponent<Button>();
        audioSource = GetComponent<AudioSource>();
    }
    public override void Interact()
    {
        if (button != null)
        {
            //Debug.Log("Button Clicked");
            if (audioSource != null)
            {
                audioSource.Play();
            }
            button.onClick.Invoke();
        }
    }
    public override string GetInteractionPrompt()
    {
        return "";
    }
}