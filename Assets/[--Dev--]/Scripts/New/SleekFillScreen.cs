
using UnityEngine;


[RequireComponent(typeof(SpriteRenderer))]
public class SleekFillScreen : MonoBehaviour
{
    private SpriteRenderer _sleekRenderer;
    private Camera _sleekCamera;

    private void Awake()
    {
        _sleekRenderer = GetComponent<SpriteRenderer>();
        _sleekCamera = Camera.main;
    }

    // Start is called before the first frame update


    // Update is called once per frame
    void Update()
    {
        SleeUpdateFillScreen();
    }

    private void SleeUpdateFillScreen()
    {
        var sleekHeight = _sleekCamera.orthographicSize * 2;
        var sleekWidth = sleekHeight * Screen.width / Screen.height;

        var sleekAspect = (float)Screen.width / Screen.height;
        var sleekImgAspect = _sleekRenderer.sprite.bounds.extents.x / _sleekRenderer.sprite.bounds.extents.y;

        if (sleekAspect >= sleekImgAspect)
        {
            transform.localScale = Vector3.one * sleekWidth / (2 * _sleekRenderer.sprite.bounds.extents.x);
        }
        else
        {
            transform.localScale = Vector3.one * sleekHeight / (2 * _sleekRenderer.sprite.bounds.extents.y);
        }
    }
}
