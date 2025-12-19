using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class PhotoPieceRotator : MonoBehaviour
{

    private Transform _rotationWidget;
    public GraphicRaycaster raycaster;
    public EventSystem eventSystem;

    //[SerializeField]
    //private GameObject _image;

    [SerializeField]
    private bool _rotatesCounterClockwise;

    private bool _mouseOverRotator = false;

    public bool MouseOverRotator => _mouseOverRotator;

    public GameObject SelectedImage { get; set; } = null;

    [SerializeField]
    private PhotoPieceRotator _otherRotator;

    public static event Action<UIDrag> _onPhotoPieceRotated;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<Image>().color = new Color(.5f, 1, 1,  0);
    }

    // Update is called once per frame
    void Update()
    {
        _mouseOverRotator = IsPointerOverRotator();

        if (_mouseOverRotator && SelectedImage != null)
        {
            if (InputManager.MouseReleasedThisFrame)
                RotateObject();
        }


    }

    public void CalculatePosition()
    {
        /*if (SelectedImage.GetComponent<UIDrag>().SwapRotationOffset)
        {
            //transform.position = SelectedImage.transform.position + SelectedImage.GetComponent<UIDrag>().RotatorOffsetTop2*SelectedImage.GetComponent<UIDrag>().ScaleFactor;
            transform.position = SelectedImage.transform.position +
            Vector3.up * (SelectedImage.GetComponent<UIDrag>().Height / 2 + 10f);


            if (_rotatesCounterClockwise)
                transform.position -= Vector3.right * 50;
        }
        else
        {
            //transform.position = SelectedImage.transform.position + SelectedImage.GetComponent<UIDrag>().RotatorOffsetTop*SelectedImage.GetComponent<UIDrag>().ScaleFactor;
            transform.position = SelectedImage.transform.position +
            Vector3.up * (SelectedImage.GetComponent<UIDrag>().Height / 2 + 10f);

            if (_rotatesCounterClockwise)
                transform.position -= Vector3.right * 50;
        }*/
        transform.position = SelectedImage.transform.position +
            Vector3.up * (SelectedImage.GetComponent<UIDrag>().Height / 2 + 10f) ;
        
         if (_rotatesCounterClockwise)
                transform.position -= Vector3.right * 50;
    }

    public void RotateObject()
    {
        SelectedImage.GetComponent<UIDrag>().SwapRotationOffset = !SelectedImage.GetComponent<UIDrag>().SwapRotationOffset;

        if (_rotatesCounterClockwise)
        {
            SelectedImage.transform.Rotate(Vector3.forward, 90);

            if (SelectedImage.GetComponent<UIDrag>().Alignment < PhotoPuzzleAlignment.LEFT)
                SelectedImage.GetComponent<UIDrag>().Alignment++;
            else
                SelectedImage.GetComponent<UIDrag>().Alignment = PhotoPuzzleAlignment.TOP;
        }
        else
        {
            SelectedImage.transform.Rotate(Vector3.forward, -90);

            if (SelectedImage.GetComponent<UIDrag>().Alignment > PhotoPuzzleAlignment.TOP)
                SelectedImage.GetComponent<UIDrag>().Alignment--;
            else
                SelectedImage.GetComponent<UIDrag>().Alignment = PhotoPuzzleAlignment.LEFT;
        }

        /*temp = SelectedImage.GetComponent<UIDrag>().OffsetX;
        SelectedImage.GetComponent<UIDrag>().OffsetX = SelectedImage.GetComponent<UIDrag>().OffsetY;
        SelectedImage.GetComponent<UIDrag>().OffsetY = temp;

        if (SelectedImage.GetComponent<UIDrag>().Alignment == PhotoPuzzleAlignment.LEFT)
        {
            var v = SelectedImage.GetComponent<UIDrag>().OffsetX - SelectedImage.GetComponent<UIDrag>().ScaleFactor * 256;

            Debug.Log("offset x is " + SelectedImage.GetComponent<UIDrag>().OffsetX);
            //SelectedImage.GetComponent<UIDrag>().OffsetX -= v * 2;
        }*/
        
        
        var temp = SelectedImage.GetComponent<UIDrag>().Width;
        SelectedImage.GetComponent<UIDrag>().Width = SelectedImage.GetComponent<UIDrag>().Height;
        SelectedImage.GetComponent<UIDrag>().Height = temp;

        Debug.Log("offsetx: " + SelectedImage.GetComponent<UIDrag>().OffsetX);
        Debug.Log("offsety: " + SelectedImage.GetComponent<UIDrag>().NewYOffet);

        _onPhotoPieceRotated?.Invoke(SelectedImage.GetComponent<UIDrag>());

        CalculatePosition();
        _otherRotator.CalculatePosition();
        

    }

    bool IsPointerOverRotator()
    {
        PointerEventData pointerData = new PointerEventData(eventSystem)
        {
            position = Input.mousePosition
        };

        List<RaycastResult> results = new List<RaycastResult>();
        raycaster.Raycast(pointerData, results);
        return results.Count == 1 && results[0].gameObject == this.gameObject;
    }

}
