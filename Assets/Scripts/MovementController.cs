using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI;

public class MovementController : MonoBehaviour
{
    private InputSystem_Actions _inputSystemActions;
 
    private InputAction _leftClickAction;
    private InputAction _rightClickAction;
   
    [SerializeField]
    private Texture2D _cursorTexture;
   
    [SerializeField]
    private Camera _camera;
    [SerializeField] 
    private Vector4 areaRestriction;
    [SerializeField]
    private float _cameraSpeed = 1.0f;
    
    [SerializeField] 
    private GameObject _pointerArrows;
    [SerializeField] 
    private NavMeshAgent _agent;


    private Transform _cameraHandler;
    
    private void Awake()
    {
        _inputSystemActions = new InputSystem_Actions();
        _leftClickAction = _inputSystemActions.Player.LeftClick;
        _rightClickAction = _inputSystemActions.Player.RightClick;
        
       
    }

    void OnEnable()
    {
        _inputSystemActions.Enable();
        _leftClickAction.performed += OnLeftClick;
        _rightClickAction.performed += OnRightClick;
        _cameraHandler = _camera.transform.parent;
        Cursor.SetCursor(_cursorTexture, Vector2.zero, CursorMode.Auto);
        
    }

    private void Update()
    {
        ClampedCameraMovement();
    }

    private void ClampedCameraMovement()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        mousePos.x /= Screen.width;
        mousePos.y /= Screen.height;

        mousePos.x -= 0.5f;
        mousePos.y -= 0.5f;
        if(mousePos.x > -0.4f && mousePos.x < 0.4f && mousePos.y > -0.4f && mousePos.y < 0.4f)
            return;
        
        Vector3 cameraPos = _camera.transform.position;
        cameraPos += new Vector3(mousePos.x,0,mousePos.y) * (Time.deltaTime * _cameraSpeed);
        
        cameraPos.x = Mathf.Clamp(cameraPos.x, areaRestriction.x, areaRestriction.y);
        cameraPos.z = Mathf.Clamp(cameraPos.z, areaRestriction.z, areaRestriction.w);
        _camera.transform.position = cameraPos;
        
    }

    private void OnRightClick(InputAction.CallbackContext obj)
    {
        RaycastHit hit;
        if (Physics.Raycast(MouseRay(), out hit))
        {
            if (hit.collider != null)
            {
                _pointerArrows.transform.position = hit.point;
                _agent.SetDestination(hit.point);
            }
        }
        
    }

    private void OnLeftClick(InputAction.CallbackContext obj)
    {
        //throw new System.NotImplementedException();
    }

    private Ray MouseRay()
    {
        return _camera.ScreenPointToRay(Mouse.current.position.ReadValue());
    }


    private void OnDisable()
    {
        if (_inputSystemActions == null)
            return;

        _leftClickAction.performed -= OnLeftClick;
        _rightClickAction.performed -= OnRightClick;
        _inputSystemActions.Disable();
    }

    private void OnDestroy()
    {
        _inputSystemActions?.Dispose();
    }
}
