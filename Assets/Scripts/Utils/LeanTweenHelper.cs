using UnityEngine;

namespace PokeClone.Utils
{
    /// <summary>
    /// Simplified animation helper that mimics LeanTween functionality
    /// This is a placeholder - in production, install the actual LeanTween package
    /// </summary>
    public static class LeanTween
    {
        public static LTDescr alphaCanvas(CanvasGroup canvasGroup, float to, float time)
        {
            return new LTDescr(canvasGroup, to, time);
        }

        public static LTDescr alphaText(RectTransform rectTransform, float to, float time)
        {
            var text = rectTransform.GetComponent<TMPro.TMP_Text>();
            if (text != null)
            {
                return new LTDescr(text, to, time);
            }
            return new LTDescr(null, to, time);
        }

        public static LTDescr moveX(RectTransform rectTransform, float to, float time)
        {
            return new LTDescr(rectTransform, to, time);
        }

        public static void cancel(GameObject gameObject)
        {
            // Cancel animations for this object
        }

        public static void cancel(RectTransform rectTransform)
        {
            // Cancel animations for this rect transform
        }
    }

    public class LTDescr
    {
        private object target;
        private float endValue;
        private float duration;
        private System.Action onCompleteCallback;
        private float delay = 0f;
        private int loopCount = 0;

        public LTDescr(object target, float endValue, float duration)
        {
            this.target = target;
            this.endValue = endValue;
            this.duration = duration;
        }

        public LTDescr setEaseOutQuad()
        {
            return this;
        }

        public LTDescr setEaseInQuad()
        {
            return this;
        }

        public LTDescr setEaseShake()
        {
            return this;
        }

        public LTDescr setOnComplete(System.Action callback)
        {
            onCompleteCallback = callback;
            onCompleteCallback?.Invoke();
            return this;
        }

        public LTDescr setDelay(float delayTime)
        {
            delay = delayTime;
            return this;
        }

        public LTDescr setLoopCount(int count)
        {
            loopCount = count;
            return this;
        }
    }
}