using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Runtime.CompilerServices;

class UIDragManager
{
    private static List<UIDrag> _allImages = new List<UIDrag>();

    public static List<UIDrag> AllImages => _allImages;

    public static UIDrag SelectedImage { get; set; } = null;

    public static  GraphicRaycaster raycaster => GameObject.Find("Canvas").GetComponent<GraphicRaycaster>();
    public static EventSystem eventSystem => GameObject.Find("EventSystem").GetComponent<EventSystem>();
}

public enum PhotoPuzzleAlignment{TOP,RIGHT,DOWN,LEFT,NONE};
public class UIDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    public Canvas canvas; // Assign the parent canvas here

    [SerializeField]
    private Transform _drag;
    public Transform Drag => _drag;

    private Vector3 _initialPosition;

    public Vector3 InitialPosition => _initialPosition;

    private GameObject _selactableArea;

    public bool Dropped { get; set; }

    private GameObject _leftRotator;

    public GameObject LeftRotator => _leftRotator;

    private GameObject _rightRotator;

    public GameObject RightRotator => _rightRotator;

    private bool _mouseOverImage = false;

    private bool _imageSelected = false;

    public bool ImageSelected => ImageSelected;

    [SerializeField]
    private Vector3 _rotatorOffsetTop;

    [SerializeField]
    private Vector3 _rotatorOffsetTop2;

    public Vector3 RotatorOffsetTop => _rotatorOffsetTop;
    public Vector3 RotatorOffsetTop2 => _rotatorOffsetTop2;

    [SerializeField]
    private float _offsetXMax;
    public float OffsetXMax => _offsetXMax;
    [SerializeField]
    private float _offsetYMax;
    public float OffsetYMax => _offsetYMax;

    public float NewXOffet { get; set; }
    public float NewYOffet { get; set; }

    [SerializeField]
    private float _widthMax;
    public float WidthMax => _widthMax;
    [SerializeField]
    private float _heightMax;
    public float HeightMax => _heightMax;

    private float _offsetX;
    private float _offsetY;
    private float _width;
    private float _height;

    public float Height { get => _height; set => _height = value; }
    public float Width { get => _width; set => _width = value; }

    public float OffsetX { get => _offsetX; set => _offsetX = value; }
    public float OffsetY { get => _offsetY; set => _offsetY= value; }

    //private float _scaleFactor => GetComponent<RectTransform>().sizeDelta.x / _widthMax;
    private float _scaleFactor => transform.localScale.x;

    public float ScaleFactor => _scaleFactor;

    public Vector3 Center => new Vector3(NewXOffet + (_width / 2.0f) - _scaleFactor * 256, (NewYOffet + (_height / 2.0f) - _scaleFactor * 256) * -1, 0);

    [SerializeField]
    private int _dropZoneIndex;
    public int DropZoneIndex => _dropZoneIndex;

    public bool SwapRotationOffset { get; set; } = false;

    [SerializeField]
    private PhotoPuzzleAlignment _alignment = PhotoPuzzleAlignment.TOP;
    public PhotoPuzzleAlignment Alignment { get => _alignment; set => _alignment = value; }

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        _selactableArea = transform.Find("SelectableArea").gameObject;
        canvasGroup = _selactableArea.gameObject.AddComponent<CanvasGroup>();
        _leftRotator = GameObject.Find("Canvas/LeftRotator");
        _rightRotator = GameObject.Find("Canvas/RightRotator");
        UIDragManager.AllImages.Add(this);
    }

    private void CalculateImageData()
    {
        _offsetX = _offsetXMax * _scaleFactor;
        _offsetY = _offsetYMax * _scaleFactor;
        _width = WidthMax * _scaleFactor;
        _height = HeightMax * _scaleFactor;
        NewXOffet = _offsetX;
        NewYOffet = _offsetY;

        Debug.Log("scale factor: " + _scaleFactor);
    }

    public void DisableRotators()
    {
        _leftRotator.GetComponent<Image>().color = new Color(.5f, 1, 1, 0);
        _rightRotator.GetComponent<Image>().color = new Color(.5f, 1, 1, 0);
    }

    void Start()
    {
        _initialPosition = transform.position;
        CalculateImageData();
        Debug.Log("Center of: " + gameObject.name + " = :" + Center);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        canvasGroup.alpha = 0.6f;  // Make semi-transparent while dragging
        canvasGroup.blocksRaycasts = false; // Allow drop detection

    }

    public void OnDrag(PointerEventData eventData)
    {
        //_topRotator.GetComponent<PhotoPieceRotator>().SelectedImage = null;
        //_bottomRotator.GetComponent<PhotoPieceRotator>().SelectedImage = null;
        _leftRotator.GetComponent<Image>().color = new Color(.5f, 1, 1, 0);
        _rightRotator.GetComponent<Image>().color = new Color(.5f, 1, 1, 0);
        GetComponent<RectTransform>().anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log("on end drag");
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;

        if (!Dropped)
        {
            transform.position = _initialPosition;
        }
    }

    public static void OnSelectionChanged(UIDrag oldSelection, UIDrag newSelection)
    {

    }

    public void Update()
    {
        if (InputManager.MouseReleasedThisFrame)
        {
            var res = IsPointerOverImage();

            if (UIDragManager.SelectedImage == this)
            {

                _rightRotator.GetComponent<PhotoPieceRotator>().SelectedImage = gameObject;
                _leftRotator.GetComponent<PhotoPieceRotator>().SelectedImage = gameObject;

                _rightRotator.GetComponent<PhotoPieceRotator>().CalculatePosition();
                _leftRotator.GetComponent<PhotoPieceRotator>().CalculatePosition();

                _rightRotator.GetComponent<Image>().color = new Color(.5f, 1, 1, 1);
                _leftRotator.GetComponent<Image>().color = new Color(.5f, 1, 1, 1);
            }
            else if (UIDragManager.SelectedImage == null)
            {
                //_topRotator.GetComponent<Image>().color = new Color(.5f, 1, 1, 0);
                //_bottomRotator.GetComponent<Image>().color = new Color(.5f, 1, 1, 0);
                Debug.Log("sel object is null");
                //_topRotator.GetComponent<PhotoPieceRotator>().SelectedImage = null;
                //_bottomRotator.GetComponent<PhotoPieceRotator>().SelectedImage = null;
            }
        }
    }

    public static bool IsPointerOverImage()
    {
        PointerEventData pointerData = new PointerEventData(UIDragManager.eventSystem)
        {
            position = Input.mousePosition
        };

        List<RaycastResult> results = new List<RaycastResult>();
        UIDragManager.raycaster.Raycast(pointerData, results);

        foreach (var result in results)
        {
            foreach (var img in UIDragManager.AllImages)
            {
                if (result.gameObject == img.transform.Find("SelectableArea").gameObject)
                {
                    UIDragManager.SelectedImage = img;
                    return true;
                }
            }

            if (result.gameObject == GameObject.Find("Canvas/LeftRotator") || result.gameObject == GameObject.Find("Canvas/RightRotator"))
            {
                UIDragManager.SelectedImage = result.gameObject.GetComponent<PhotoPieceRotator>().SelectedImage.GetComponent<UIDrag>();

                return true;
            }
        }

        UIDragManager.SelectedImage = null;
        return false;
    }
}