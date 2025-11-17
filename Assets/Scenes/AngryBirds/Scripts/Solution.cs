using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class Solution : MonoBehaviour, InputSystem_Actions.IPlayerActions
{
    public Vector3 _maxRotation;
    public Vector3 _minRotation;
    private float offset = -51.6f;
    public GameObject ShootPoint;
    public GameObject Bullet;
    public float ProjectileSpeed = 0;
    public float MaxSpeed;
    public float MinSpeed;
    public GameObject PotencyBar;
    private float initialScaleX;
    private Vector2 _distanceBetweenMouseAndPlayer;
    private InputSystem_Actions _action;
    private bool isRaising = false;
    private float _multiplier = 10f;
    private void Awake()
    {
        initialScaleX = PotencyBar.transform.localScale.x;
        _action = new InputSystem_Actions();
        _action.Player.SetCallbacks(this);
    }
    private void OnEnable()
    {
        _action.Enable();
    }
    private void OnDisable()
    {
        _action.Disable();
    }
    private void Update()
    {
        if(isRaising)
        {
            ProjectileSpeed = Mathf.Max(Mathf.Min(Time.deltaTime * _multiplier + ProjectileSpeed,MaxSpeed),MinSpeed); //cada frame s'ha de fer més gran
            CalculateBarScale();
        }
    }
    public void CalculateBarScale()
    {
        PotencyBar.transform.localScale = new Vector3(Mathf.Lerp(0, initialScaleX, ProjectileSpeed / MaxSpeed),
            transform.localScale.y,
            transform.localScale.z);
    }
    public void OnMousePos(InputAction.CallbackContext context)
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(context.ReadValue<Vector2>()); //obtenir el valor del click del cursor 
        _distanceBetweenMouseAndPlayer = mousePos - ShootPoint.transform.position; //obtenir el vector distància entre el canó i el cursor
        var angle = (Mathf.Atan2(_distanceBetweenMouseAndPlayer.y,
            _distanceBetweenMouseAndPlayer.x) * 180f / Mathf.PI + offset);
        angle = Mathf.Max(_minRotation.z, Mathf.Min(_maxRotation.z, angle));
        transform.rotation = Quaternion.Euler(0, 0, angle); //en quin dels tres eixos va l'angle?
    }
    public void OnLeftClick(InputAction.CallbackContext context)
    {
        if(context.started)
        {
            isRaising = true;
        }
        if (context.canceled)
        {
            var projectile = Instantiate(Bullet,ShootPoint.transform.position, Quaternion.identity); //canviar la posició on s'instancia
            projectile.GetComponent<Rigidbody2D>().linearVelocity = 
                _distanceBetweenMouseAndPlayer.normalized * ProjectileSpeed; //quina velocitat ha de tenir la bala? s'ha de fer alguna cosa al vector direcció?
            ProjectileSpeed = 0f;
            isRaising = false;
        }
    }
}
