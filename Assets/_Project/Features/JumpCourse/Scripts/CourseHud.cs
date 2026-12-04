using System.Text;
using Game.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Features.JumpCourse
{
    /// <summary>
    /// Minimal uGUI HUD: elapsed time, deaths, checkpoint toast, and CLEAR with the final time.
    /// Builds its own Canvas at runtime so the scene needs only this component.
    /// </summary>
    public sealed class CourseHud : MonoBehaviour
    {
        [SerializeField] private CourseManager _course;
        [SerializeField] private int _fontSize = 32;
        [SerializeField] private int _clearFontSize = 96;
        [Tooltip("Seconds the checkpoint message stays on screen.")]
        [SerializeField] private float _toastTime = 1.5f;

        private readonly StringBuilder _builder = new StringBuilder(64);
        private Text _statsText;
        private Text _centerText;
        private int _shownCentiseconds = -1;
        private int _shownDeaths = -1;
        private float _toastTimer;

        private void Awake()
        {
            if (_course == null)
            {
                _course = FindFirstObjectByType<CourseManager>();
            }

            BuildCanvas();
        }

        private void OnEnable()
        {
            CourseEvents.RunStarted += HandleRunStarted;
            CourseEvents.CheckpointReached += HandleCheckpoint;
            CourseEvents.GoalReached += HandleGoal;
        }

        private void OnDisable()
        {
            CourseEvents.RunStarted -= HandleRunStarted;
            CourseEvents.CheckpointReached -= HandleCheckpoint;
            CourseEvents.GoalReached -= HandleGoal;
        }

        private void Update()
        {
            if (_course == null)
            {
                return;
            }

            int centiseconds = Mathf.FloorToInt(_course.ElapsedTime * 100f);
            if (centiseconds != _shownCentiseconds || _course.DeathCount != _shownDeaths)
            {
                _shownCentiseconds = centiseconds;
                _shownDeaths = _course.DeathCount;
                RefreshStats();
            }

            if (_toastTimer > 0f)
            {
                _toastTimer -= Time.deltaTime;
                if (_toastTimer <= 0f && !_course.IsCleared)
                {
                    _centerText.text = string.Empty;
                }
            }
        }

        private void RefreshStats()
        {
            _builder.Clear();
            _builder.Append("TIME  ");
            AppendTime(_builder, _shownCentiseconds);
            _builder.Append("\nDEATHS  ").Append(_shownDeaths);
            _builder.Append("\n<size=20>R: restart  ·  Esc: free cursor</size>");
            _statsText.text = _builder.ToString();
        }

        private void HandleRunStarted()
        {
            _toastTimer = 0f;
            _centerText.text = string.Empty;
            _centerText.fontSize = _clearFontSize;
        }

        private void HandleCheckpoint(int index)
        {
            if (_course != null && _course.IsCleared)
            {
                return;
            }

            _builder.Clear();
            _builder.Append("CHECKPOINT ").Append(index + 1);
            _centerText.fontSize = _fontSize + 8;
            _centerText.text = _builder.ToString();
            _toastTimer = _toastTime;
        }

        private void HandleGoal(float time)
        {
            _toastTimer = 0f;
            _builder.Clear();
            _builder.Append("CLEAR!\n<size=48>");
            AppendTime(_builder, Mathf.FloorToInt(time * 100f));
            _builder.Append("</size>\n<size=24>Press R to run again</size>");
            _centerText.fontSize = _clearFontSize;
            _centerText.text = _builder.ToString();
        }

        private static void AppendTime(StringBuilder builder, int centiseconds)
        {
            int minutes = centiseconds / 6000;
            int seconds = centiseconds / 100 % 60;
            int hundredths = centiseconds % 100;
            builder.Append(minutes).Append(':');
            if (seconds < 10)
            {
                builder.Append('0');
            }

            builder.Append(seconds).Append('.');
            if (hundredths < 10)
            {
                builder.Append('0');
            }

            builder.Append(hundredths);
        }

        private void BuildCanvas()
        {
            var canvasGo = new GameObject("HUD Canvas", typeof(Canvas), typeof(CanvasScaler));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _statsText = CreateText(canvasGo.transform, "Stats", font, _fontSize, TextAnchor.UpperLeft,
                new Vector2(0f, 1f), new Vector2(32f, -24f), new Vector2(700f, 200f));
            _centerText = CreateText(canvasGo.transform, "Center", font, _clearFontSize, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f), new Vector2(0f, 220f), new Vector2(1400f, 400f));
            _centerText.text = string.Empty;
        }

        private static Text CreateText(Transform parent, string objectName, Font font, int size, TextAnchor alignment,
            Vector2 anchor, Vector2 position, Vector2 sizeDelta)
        {
            var go = new GameObject(objectName, typeof(RectTransform), typeof(Text), typeof(Shadow));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = sizeDelta;

            var text = go.GetComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.alignment = alignment;
            text.color = Color.white;
            text.supportRichText = true;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;

            var shadow = go.GetComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.8f);
            shadow.effectDistance = new Vector2(2f, -2f);
            return text;
        }
    }
}
