using Animancer;
using UnityEngine;
using UnityEngine.InputSystem;

public class TrajectoryHandler : MonoBehaviour
{
    [SerializeField] private AnimancerComponent _animancer;
    [SerializeField] private AnimationClip _idleClip;
    [SerializeField] private AnimationClip _otherClip;

    private void Start()
    {
        
    }
    
    private void Update()
    {
        if (Keyboard.current.gKey.wasPressedThisFrame) _animancer.Play(_idleClip);
        if (Keyboard.current.hKey.wasPressedThisFrame) _animancer.Play(_otherClip);
    }
}
