using System;
using UnityEngine;
using UnityEngine.Rendering;

public class CloudsManager : MonoBehaviour
{
    [SerializeField] private Volume cloudsVolume;
    [SerializeField] private Transform player;
    [SerializeField] private float cloudMaxSpeed = 1000f;
    public static CloudsManager Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }
    public void SetCloudDirection(Vector2 direction)
    {
        float degrees = Mathf.Repeat(Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 180f,360f);
        cloudsVolume.profile.TryGet(out VolumetricClouds clouds);
        if (clouds != null)
        {
            float smoothedAngle = Mathf.MoveTowardsAngle(
                clouds.globalOrientation.value,
                degrees,
                10 * Time.deltaTime
            );
            smoothedAngle = Mathf.Repeat(smoothedAngle, 360f);
            //Debug.Log("Setting cloud direction. Target angle: " + degrees + " | Smoothed angle: " + smoothedAngle);
            clouds.globalOrientation.value = smoothedAngle;
            //Debug.Log("clouds.globalOrientation.value: " + clouds.globalOrientation.value);
        }
    }
    public void SetCloudSpeed(float speed)
    {
        cloudsVolume.profile.TryGet(out VolumetricClouds clouds);
        if (clouds != null)
        {
            clouds.globalSpeed.value = speed;
        }
    }
    private void Update()
    {
        if (player != null)
        {
            Vector3 playerPosition = player.position;
            playerPosition += FloatingOrigin.Instance.GetOffsetPosition();
            var (windDirection, windSpeed) = Wind.Instance.GetWindAtPosition(playerPosition);
            //Debug.Log("Wind Direction: " + windDirection + " | Wind Speed: " + windSpeed);
            SetCloudDirection(windDirection);
            SetCloudSpeed(windSpeed * cloudMaxSpeed);
        }
    }
}
