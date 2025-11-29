using UnityEngine;
using System;

/// <summary>
/// Base weapon class for shooting mechanics
/// </summary>
public class Weapon : MonoBehaviour
{
    [Header("Weapon Info")]
    [SerializeField] protected string weaponName = "Weapon";
    [SerializeField] protected Sprite weaponIcon;

    [Header("Shooting")]
    [SerializeField] protected Transform firePoint;
    [SerializeField] protected GameObject projectilePrefab;
    [SerializeField] protected float fireRate = 10f;
    [SerializeField] protected float damage = 10f;
    [SerializeField] protected float projectileSpeed = 30f;
    [SerializeField] protected bool isAutomatic = true;

    [Header("Ammo")]
    [SerializeField] protected int magazineSize = 30;
    [SerializeField] protected int currentAmmo;
    [SerializeField] protected int reserveAmmo = 120;
    [SerializeField] protected float reloadTime = 2f;

    [Header("Spread")]
    [SerializeField] protected float spreadAngle = 2f;
    [SerializeField] protected float aimSpreadMultiplier = 0.3f;

    [Header("Recoil")]
    [SerializeField] protected float recoilAmount = 0.5f;
    [SerializeField] protected float recoilRecoverySpeed = 5f;

    [Header("Effects")]
    [SerializeField] protected ParticleSystem muzzleFlash;
    [SerializeField] protected AudioClip fireSound;
    [SerializeField] protected AudioClip reloadSound;
    [SerializeField] protected AudioClip emptySound;

    protected float nextFireTime = 0f;
    protected bool isReloading = false;
    protected bool isAiming = false;
    protected AudioSource audioSource;

    public event Action<int, int> OnAmmoChanged;
    public event Action OnFire;
    public event Action OnReloadStart;
    public event Action OnReloadComplete;

    protected virtual void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    protected virtual void Start()
    {
        currentAmmo = magazineSize;
        OnAmmoChanged?.Invoke(currentAmmo, reserveAmmo);
    }

    protected virtual void Update()
    {
        HandleInput();
    }

    protected virtual void HandleInput()
    {
        if (isAutomatic)
        {
            if (Input.GetButton("Fire1"))
            {
                TryFire();
            }
        }
        else
        {
            if (Input.GetButtonDown("Fire1"))
            {
                TryFire();
            }
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            TryReload();
        }

        isAiming = Input.GetButton("Fire2");
    }

    public virtual void TryFire()
    {
        if (isReloading) return;
        if (Time.time < nextFireTime) return;

        if (currentAmmo <= 0)
        {
            PlaySound(emptySound);
            TryReload();
            return;
        }

        Fire();
    }

    protected virtual void Fire()
    {
        nextFireTime = Time.time + 1f / fireRate;
        currentAmmo--;

        float currentSpread = isAiming ? spreadAngle * aimSpreadMultiplier : spreadAngle;
        Vector3 spreadDirection = GetSpreadDirection(currentSpread);

        if (projectilePrefab != null && firePoint != null)
        {
            GameObject proj;

            if (ObjectPool.Instance != null)
            {
                proj = ObjectPool.Instance.Spawn("Projectile", firePoint.position, Quaternion.LookRotation(spreadDirection));
            }
            else
            {
                proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.LookRotation(spreadDirection));
            }

            if (proj != null)
            {
                Projectile projectile = proj.GetComponent<Projectile>();
                if (projectile != null)
                {
                    projectile.SetDamage(damage);
                    projectile.SetSpeed(projectileSpeed);
                    projectile.Launch(spreadDirection);
                }
            }
        }

        if (muzzleFlash != null)
        {
            muzzleFlash.Play();
        }

        PlaySound(fireSound);

        OnFire?.Invoke();
        OnAmmoChanged?.Invoke(currentAmmo, reserveAmmo);
    }

    protected Vector3 GetSpreadDirection(float spread)
    {
        Vector3 direction = firePoint.forward;

        float spreadX = UnityEngine.Random.Range(-spread, spread);
        float spreadY = UnityEngine.Random.Range(-spread, spread);

        direction = Quaternion.Euler(spreadX, spreadY, 0) * direction;

        return direction;
    }

    public virtual void TryReload()
    {
        if (isReloading) return;
        if (currentAmmo >= magazineSize) return;
        if (reserveAmmo <= 0) return;

        StartCoroutine(ReloadCoroutine());
    }

    protected virtual System.Collections.IEnumerator ReloadCoroutine()
    {
        isReloading = true;
        OnReloadStart?.Invoke();

        PlaySound(reloadSound);

        yield return new WaitForSeconds(reloadTime);

        int ammoNeeded = magazineSize - currentAmmo;
        int ammoToAdd = Mathf.Min(ammoNeeded, reserveAmmo);

        currentAmmo += ammoToAdd;
        reserveAmmo -= ammoToAdd;

        isReloading = false;
        OnReloadComplete?.Invoke();
        OnAmmoChanged?.Invoke(currentAmmo, reserveAmmo);
    }

    protected void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    public void AddAmmo(int amount)
    {
        reserveAmmo += amount;
        OnAmmoChanged?.Invoke(currentAmmo, reserveAmmo);
    }

    public string GetWeaponName() => weaponName;
    public Sprite GetWeaponIcon() => weaponIcon;
    public int GetCurrentAmmo() => currentAmmo;
    public int GetReserveAmmo() => reserveAmmo;
    public int GetMagazineSize() => magazineSize;
    public bool IsReloading() => isReloading;
    public bool IsAiming() => isAiming;
}
