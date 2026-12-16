using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using StarterAssets;

/// <summary>
/// Munición y recarga. Ponelo en el PlayerCapsule.
/// Recarga con la tecla R (se lee directo del teclado, no hace falta tocar el Input Actions).
/// </summary>
public class WeaponAmmo : MonoBehaviour
{
    [Header("Munición")]
    public int magazineSize = 12;
    public int reserveAmmo = 36;
    public int maxReserveAmmo = 60;
    public float reloadTime = 1.5f;

    [Header("HUD (opcional)")]
    public TextMeshProUGUI ammoText;

    public int CurrentAmmo { get; private set; }
    public bool IsReloading { get; private set; }

    // Para conectar sonido y partículas más adelante
    public event Action<int, int> AmmoChanged;   // (cargador, reserva)
    public event Action ReloadStarted;
    public event Action ReloadFinished;
    public event Action DryFire;                 // intentó disparar sin balas

    private Coroutine reloadRoutine;

    void Awake()
    {
        CurrentAmmo = magazineSize;
    }

    void Start()
    {
        NotifyChanged();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            StartReload();
        }
    }

    void OnEnable()
    {
        // Le avisamos al script de disparo que consulte la munición antes de disparar
        StarterAssetsInputs inputs = GetComponent<StarterAssetsInputs>();
        if (inputs != null) inputs.shootGate = TryConsume;
    }

    void OnDisable()
    {
        StarterAssetsInputs inputs = GetComponent<StarterAssetsInputs>();
        if (inputs != null) inputs.shootGate = null;

        if (reloadRoutine != null) StopCoroutine(reloadRoutine);
        reloadRoutine = null;
        IsReloading = false;
    }

    /// <summary>Gasta una bala. Devuelve false si no se puede disparar.</summary>
    public bool TryConsume()
    {
        if (IsReloading) return false;

        if (CurrentAmmo <= 0)
        {
            DryFire?.Invoke();
            StartReload();
            return false;
        }

        CurrentAmmo--;
        NotifyChanged();

        if (CurrentAmmo == 0) StartReload(); // recarga automática al vaciarse
        return true;
    }

    public void StartReload()
    {
        if (IsReloading || CurrentAmmo >= magazineSize || reserveAmmo <= 0) return;
        reloadRoutine = StartCoroutine(ReloadRoutine());
    }

    private IEnumerator ReloadRoutine()
    {
        IsReloading = true;
        ReloadStarted?.Invoke();
        UpdateText();

        yield return new WaitForSeconds(reloadTime);

        int needed = magazineSize - CurrentAmmo;
        int taken = Mathf.Min(needed, reserveAmmo);
        CurrentAmmo += taken;
        reserveAmmo -= taken;

        IsReloading = false;
        reloadRoutine = null;
        ReloadFinished?.Invoke();
        NotifyChanged();
    }

    /// <summary>Suma munición a la reserva (pickups).</summary>
    public void AddAmmo(int amount)
    {
        reserveAmmo = Mathf.Min(maxReserveAmmo, reserveAmmo + amount);
        NotifyChanged();

        if (CurrentAmmo == 0) StartReload();
    }

    private void NotifyChanged()
    {
        AmmoChanged?.Invoke(CurrentAmmo, reserveAmmo);
        UpdateText();
    }

    private void UpdateText()
    {
        if (ammoText == null) return;

        ammoText.text = IsReloading
            ? "Recargando..."
            : "Munición: " + CurrentAmmo + " / " + reserveAmmo;
    }
}