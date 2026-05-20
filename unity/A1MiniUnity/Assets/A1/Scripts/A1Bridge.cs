using UnityEngine;

public class A1Bridge : MonoBehaviour
{
    private readonly Color[] _colors =
    {
        new Color(0.10f, 0.65f, 0.80f),
        new Color(0.95f, 0.30f, 0.25f),
        new Color(0.40f, 0.80f, 0.35f),
        new Color(0.95f, 0.75f, 0.25f)
    };

    private Renderer _renderer;
    private bool _rotating;
    private int _colorIndex;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        ApplyColor();
    }

    private void Start()
    {
        SendToFlutter.Send("ready");
    }

    private void Update()
    {
        if (_rotating)
        {
            transform.Rotate(0f, 60f * Time.deltaTime, 0f, Space.World);
        }
    }

    private void OnMouseDown()
    {
        SendToFlutter.Send("clicked");
    }

    public void ReceiveFromFlutter(string message)
    {
        Debug.Log("A1Bridge received: " + message);

        switch (message)
        {
            case "ping":
                SendToFlutter.Send("pong");
                break;
            case "changeColor":
                _colorIndex = (_colorIndex + 1) % _colors.Length;
                ApplyColor();
                SendToFlutter.Send("color:" + _colorIndex);
                break;
            case "rotate":
                _rotating = !_rotating;
                SendToFlutter.Send(_rotating ? "rotate:on" : "rotate:off");
                break;
            default:
                SendToFlutter.Send("unknown:" + message);
                break;
        }
    }

    private void ApplyColor()
    {
        if (_renderer != null)
        {
            _renderer.material.color = _colors[_colorIndex];
        }
    }
}
