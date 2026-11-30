using System;
using UnityEngine;
using UnityEngine.Audio;
[RequireComponent(typeof(Rigidbody), typeof(Animator), typeof(AudioSource))]
public class PlayerController : MonoBehaviour
{
    [Header("‘изика")]
    [SerializeField] private float _jumpForce = 650f;
    [SerializeField] private float _gravityModifier = 2f;

    [Header("«вуки")]
    [SerializeField] private AudioClip _jumpSound;
    [SerializeField] private AudioClip _crashSound;

    [Header("Ёффекты")]
    [SerializeField] private ParticleSystem _dirtParticle;
    [SerializeField] private ParticleSystem _explosionParticle;
    public bool IsDead { get; private set; }

    private Rigidbody _rb;
    private Animator _anim;
    private AudioSource _audioSource;
    
    private IPlayerState _currentState;

    public event Action OnJumped;
    public event Action OnDied;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _anim = GetComponent<Animator>();
        _audioSource = GetComponent<AudioSource>();

        Physics.gravity = new Vector3(0, -9.81f * _gravityModifier, 0);
    }

    private void Start()
    {
        SwitchState(new RunningState(this));
    }

    private void Update()
    {
        _currentState?.Update();
    }

    private void OnCollisionEnter(Collision collision)
    {
        _currentState?.HandleCollision(collision);
    }

    public void SwitchState(IPlayerState newState)
    {
        _currentState?.Exit();
        _currentState = newState;
        _currentState?.Enter();
    }
    public void PerformJump()
    {
        _rb.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
        _anim.SetTrigger("Jump_trig");

        if (_jumpSound != null)
            _audioSource.PlayOneShot(_jumpSound);

        OnJumped?.Invoke();
    }

    public void SetRunningEffectsActive(bool isActive)
    {
      
        if (_dirtParticle == null) return;
        if (isActive)
           {
            _dirtParticle.Play();
        }
        else
        {
            _dirtParticle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
            
    }

    public void RunAnimationActive()
    {
        _anim.SetTrigger("Run_trig");
    }

    public void PerformDeath()
    {
        if (IsDead) return;
        IsDead = true;
        _anim.SetBool("Death_b", true);

        if (_explosionParticle != null)
        {
            _explosionParticle.Play();
            
        }
           

        if (_crashSound != null)
            _audioSource.PlayOneShot(_crashSound);

        OnDied?.Invoke();
    }
}
