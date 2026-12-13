using System.IO;
using UnityEngine;
using UnityEngine.UI;

namespace SlotLock
{
    /// <summary>Owns the visuals for one inventory slot. The grid owns its lifetime.</summary>
    internal sealed class SlotIndicator : MonoBehaviour
    {
        private const string IconResource = "SlotLock.Assets.lock.png";
        private static Sprite _lockSprite;

        private RectTransform _icon;
        private GameObject _border;
        private Image[] _edges;

        internal static void LoadIcon()
        {
            if (_lockSprite != null) return;

            using Stream stream = typeof(SlotIndicator).Assembly.GetManifestResourceStream(IconResource);
            if (stream != null)
            {
                using var reader = new BinaryReader(stream);
                byte[] bytes = reader.ReadBytes((int)stream.Length);

                var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (texture.LoadImage(bytes, markNonReadable: true))
                {
                    texture.wrapMode = TextureWrapMode.Clamp;
                    _lockSprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height),
                        new Vector2(0.5f, 0.5f));
                    return;
                }

                Destroy(texture);
            }

            SlotLockPlugin.Log.LogWarning("Could not load the padlock icon. Using the lock border instead.");
        }

        internal void Refresh(InventoryElement element, bool visible, LockOverlayStyle style)
        {
            bool showIcon = visible && style == LockOverlayStyle.Icon && _lockSprite != null && element.m_icon != null;
            bool showBorder = visible && !showIcon;

            if (showIcon) UpdateIconLayout(element.m_icon.rectTransform);
            if (_icon != null && _icon.gameObject.activeSelf != showIcon) _icon.gameObject.SetActive(showIcon);

            if (showBorder && _border == null) CreateBorder();
            if (_border != null && _border.activeSelf != showBorder) _border.SetActive(showBorder);
            if (showBorder) UpdateBorderAppearance();
        }

        private void UpdateIconLayout(RectTransform itemIcon)
        {
            if (_icon == null) _icon = CreateIcon();

            // Keep the badge beside the item image so mods that clone the image don't clone the badge.
            if (_icon.parent != itemIcon.parent)
            {
                _icon.SetParent(itemIcon.parent, worldPositionStays: false);
                _icon.SetSiblingIndex(itemIcon.GetSiblingIndex() + 1);
            }

            if (_icon.anchorMin != itemIcon.anchorMin) _icon.anchorMin = itemIcon.anchorMin;
            if (_icon.anchorMax != itemIcon.anchorMax) _icon.anchorMax = itemIcon.anchorMax;
            if (_icon.pivot != itemIcon.pivot) _icon.pivot = itemIcon.pivot;
            if (_icon.sizeDelta != itemIcon.sizeDelta) _icon.sizeDelta = itemIcon.sizeDelta;
            if (_icon.anchoredPosition3D != itemIcon.anchoredPosition3D) _icon.anchoredPosition3D = itemIcon.anchoredPosition3D;
            if (_icon.localRotation != itemIcon.localRotation) _icon.localRotation = itemIcon.localRotation;
            if (_icon.localScale != itemIcon.localScale) _icon.localScale = itemIcon.localScale;
        }

        private static RectTransform CreateIcon()
        {
            var root = new GameObject("SlotLock_Icon", typeof(RectTransform), typeof(LayoutElement));
            root.GetComponent<LayoutElement>().ignoreLayout = true;

            var image = new GameObject("Padlock", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            RectTransform rect = image.rectTransform;
            rect.SetParent(root.transform, worldPositionStays: false);
            rect.anchorMin = new Vector2(0.52f, 0.16f);
            rect.anchorMax = new Vector2(0.92f, 0.73f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            image.sprite = _lockSprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
            return (RectTransform)root.transform;
        }

        private void CreateBorder()
        {
            _border = new GameObject("SlotLock_Indicator", typeof(RectTransform));
            var rect = (RectTransform)_border.transform;
            rect.SetParent(transform, worldPositionStays: false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            _edges = new[]
            {
                AddEdge(rect, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f)), // top
                AddEdge(rect, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f)), // bottom
                AddEdge(rect, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f)), // left
                AddEdge(rect, new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(1f, 0.5f))  // right
            };
        }

        private static Image AddEdge(RectTransform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot)
        {
            var image = new GameObject("Edge", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            RectTransform rect = image.rectTransform;
            rect.SetParent(parent, worldPositionStays: false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = Vector2.zero;
            image.raycastTarget = false;
            return image;
        }

        private void UpdateBorderAppearance()
        {
            Color color = ModConfig.OverlayColor.Value;
            float thickness = ModConfig.OverlayThickness.Value;
            foreach (Image edge in _edges)
            {
                edge.color = color;
                RectTransform rect = edge.rectTransform;
                bool horizontal = rect.anchorMin.x != rect.anchorMax.x;
                Vector2 size = horizontal ? new Vector2(0f, thickness) : new Vector2(thickness, 0f);
                if (rect.sizeDelta != size) rect.sizeDelta = size;
            }
        }
    }
}
