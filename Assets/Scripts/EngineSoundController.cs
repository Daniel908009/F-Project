using System;
using UnityEngine;

public class EngineSoundController : MonoBehaviour
{
    [SerializeField] private FloatingObject SubmarineFloatingObject;
    private AudioSource engineAudioSource;

    private void Awake()
    {
        engineAudioSource = GetComponent<AudioSource>();
    }

    private bool playing = false;
    private void Update()
    {
        if (engineAudioSource != null)
        {
            engineAudioSource.pitch = TimeControl.Instance.GetTimeScale();
            if (!PowerManager.Instance.IsPowered(PowerCircuit.Engines))
            {
                engineAudioSource.Stop();
                playing = false;
            }
            else if (!playing)
            {
                engineAudioSource.Play();
                playing = true;
            }
        }
        float volume = Mathf.Lerp(0.1f, 1f, Math.Abs(SubmarineFloatingObject.CurrentSpeed) / SubmarineFloatingObject.MaximumSpeed);
        engineAudioSource.volume = volume;
    }
}
