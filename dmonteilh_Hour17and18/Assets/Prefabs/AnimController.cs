using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimController : MonoBehaviour
{
    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            _animator.SetTrigger("Scale");
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            _animator.SetTrigger("Spin");
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            _animator.SetTrigger("Hover");
        }
    }
}
