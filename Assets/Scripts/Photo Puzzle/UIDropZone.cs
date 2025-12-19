using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIDropZone : MonoBehaviour, IDropHandler
{
    private GameObject[] _dropZones = new GameObject[5];

    [SerializeField]
    private List<UIDrag> _photoPieces;

    private PhotoPuzzleAlignment _alignment = PhotoPuzzleAlignment.TOP;

    private bool _initialized = false;

    private int _dropCount = 0;

    private void Awake()
    {
        _dropZones[0] = transform.Find("DropPiece0").gameObject;
        _dropZones[1] = transform.Find("DropPiece1").gameObject;
        _dropZones[2] = transform.Find("DropPiece2").gameObject;
        _dropZones[3] = transform.Find("DropPiece3").gameObject;
        _dropZones[4] = transform.Find("DropPiece4").gameObject;

        PhotoPieceRotator._onPhotoPieceRotated += OnPhotoPieceRotated;
    }

    private void OnPhotoPieceRotated(UIDrag photoPiece)
    {
        Debug.Log("alignment: " + photoPiece.Alignment);
        CalculatePosition(photoPiece.DropZoneIndex);
    }

    void Start()
    {
        //CalculatePositions();
    }

    void Update()
    {
        if (!_initialized)
        {
            
            CalculatePositions();
            _initialized = true;
        }
        
    }

    public void CalculatePosition(int dropZoneIndex)
    {
        var temp = 0.0f;
        if (_photoPieces[dropZoneIndex].Alignment == PhotoPuzzleAlignment.TOP)
        {
            _photoPieces[dropZoneIndex].NewXOffet = _photoPieces[dropZoneIndex].OffsetX;
           _photoPieces[dropZoneIndex].NewYOffet = _photoPieces[dropZoneIndex].OffsetY;
        }

        else if (_photoPieces[dropZoneIndex].Alignment == PhotoPuzzleAlignment.LEFT)
        {
            temp = _photoPieces[dropZoneIndex].OffsetX;
            _photoPieces[dropZoneIndex].NewXOffet = 512 * _photoPieces[dropZoneIndex].ScaleFactor - _photoPieces[dropZoneIndex].OffsetY - _photoPieces[dropZoneIndex].Width;
            _photoPieces[dropZoneIndex].NewYOffet = temp;
        }

        else if (_photoPieces[dropZoneIndex].Alignment == PhotoPuzzleAlignment.RIGHT)
        {
            temp = _photoPieces[dropZoneIndex].OffsetX;
            _photoPieces[dropZoneIndex].NewXOffet =_photoPieces[dropZoneIndex].OffsetY;
            _photoPieces[dropZoneIndex].NewYOffet = temp;
        }

        else
        {
            Debug.Log("else...");
            _photoPieces[dropZoneIndex].NewYOffet = 512 * _photoPieces[dropZoneIndex].ScaleFactor -_photoPieces[dropZoneIndex].OffsetY - _photoPieces[dropZoneIndex].Height;
            _photoPieces[dropZoneIndex].NewXOffet =_photoPieces[dropZoneIndex].OffsetX;
        }


        var v = new Vector3(0, 0, 0) + _photoPieces[dropZoneIndex].Center;
        //var u = _photoPieces[dropZoneIndex].Center.x
        //if (_alignment == PhotoPuzzleAlignment.LEFT)
            //v.x *= -1;

        if (_alignment == PhotoPuzzleAlignment.RIGHT)
            v.y *= -1;

        if (_alignment == PhotoPuzzleAlignment.DOWN)
            v.x *= -1;

        _dropZones[dropZoneIndex].transform.localPosition = v;
        Debug.Log("drop zone local pos: " + _dropZones[dropZoneIndex].transform.localPosition);
    }

    private void CalculatePositions()
    {
        for (int i = 0; i < 5; i++)
        {
            CalculatePosition(i);
        }
        
    }

    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;
        var dragscript = dropped.GetComponent<UIDrag>();

        Debug.Log("dist: " + Vector3.Distance(dragscript.Drag.parent.gameObject.transform.position, _dropZones[dragscript.DropZoneIndex].transform.position));

        if (dropped != null && dragscript.Alignment == _alignment && Vector3.Distance(dragscript.Drag.parent.gameObject.transform.position, _dropZones[dragscript.DropZoneIndex].transform.position) < 5f)
        {
            Debug.Log("dropped successfully!");
            dropped.transform.position = _dropZones[dragscript.DropZoneIndex].transform.position;
            dragscript.Dropped = true;
            dragscript.DisableRotators();
            _dropCount++;
            if (_dropCount == 1)
                _alignment = dragscript.Alignment;
        }
        else
        {
            dropped.transform.position = dragscript.InitialPosition;
        }
    }
}