using HMUI;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
#if LEGATO_BEFORE_MULTIPLAYER
#nullable enable annotations
using PauseImage = UnityEngine.UI.Image;
#else
using PauseImage = HMUI.ImageView;
#endif

namespace IForgor.UI
{
	internal class UIGroup : MonoBehaviour
	{
		private AssetLoader _assetLoader;

		public PauseImage bloqImage;
		public PauseImage directionImage;
		public PauseImage cutAngleImage;
		public PauseImage saberBgImage;
		public PauseImage saberFgImage;
		public NoteData noteData = null;
		public NoteCutInfo? noteCutInfo;
		public Color noteColor;
		public Color saberColor;

		[Inject]
		internal void Construct(AssetLoader assetLoader)
		{
			_assetLoader = assetLoader;
		}

		public void Initialize() {
			bloqImage = CreateImage("IFBloqImage", transform);
			bloqImage.rectTransform.localScale = Vector3.one * 0.075f;
			bloqImage.rectTransform.localPosition = Vector3.zero;
			bloqImage.sprite = _assetLoader.spr_bloq;
			bloqImage.type = Image.Type.Simple;
			bloqImage.color = Color.red;
			bloqImage.material = _assetLoader.mat_UINoGlow;
			//ReflectionUtil.SetField<ImageView, float>(bloqImage, "_skew", 0.18f);
			//bloqImage.SetVerticesDirty();
			// Skew cringe? ^^

			directionImage = CreateImage("IFDirectionImage", bloqImage.transform);
			directionImage.rectTransform.localScale = Vector3.one;
			directionImage.rectTransform.localPosition = Vector3.zero;
			directionImage.sprite = _assetLoader.spr_dot;
			directionImage.type = Image.Type.Simple;
			directionImage.color = Color.white;
			directionImage.material = _assetLoader.mat_UINoGlow;

			cutAngleImage = CreateImage("IFCutAngleImage", bloqImage.transform);
			cutAngleImage.rectTransform.localScale = Vector3.one * 1.2f;
			cutAngleImage.rectTransform.localPosition = Vector3.zero;
			cutAngleImage.sprite = _assetLoader.spr_cut_arrow;
			cutAngleImage.type = Image.Type.Simple;
			cutAngleImage.color = new Color(1.0f, 1.0f, 1.0f, 0.75f);
			cutAngleImage.material = _assetLoader.mat_UINoGlow;
			cutAngleImage.enabled = false;

			saberBgImage = CreateImage("IFSaberBGImage", transform);
			saberBgImage.rectTransform.localScale = Vector3.one * 0.075f;
			saberBgImage.rectTransform.localPosition = new Vector3(0.0f, 10.0f, 0.0f);
			saberBgImage.sprite = _assetLoader.spr_saber_bg;
			saberBgImage.type = Image.Type.Simple;
			saberBgImage.color = Color.white;
			saberBgImage.material = _assetLoader.mat_UINoGlow;

			saberFgImage = CreateImage("IFSaberFGImage", saberBgImage.transform);
			saberFgImage.rectTransform.localScale = Vector3.one;
			saberFgImage.rectTransform.localPosition = Vector3.zero;
			saberFgImage.sprite = _assetLoader.spr_saber_fg;
			saberFgImage.type = Image.Type.Simple;
			saberFgImage.color = Color.white;
			saberFgImage.material = _assetLoader.mat_UINoGlow;
		}

		private static PauseImage CreateImage(string name, Transform parent) {
			var image = new GameObject(name) { layer = parent.gameObject.layer }.AddComponent<PauseImage>();
			image.transform.SetParent(parent, false);
			image.raycastTarget = false;
			return image;
		}

		public void SetNoteData(NoteData noteData) {
			this.noteData = noteData;

			bloqImage.sprite = _assetLoader.spr_bloq;
			directionImage.sprite = _assetLoader.spr_arrow;

			RectTransform bloqRootTransform = bloqImage.rectTransform;
			switch (noteData.cutDirection) {
				case NoteCutDirection.Down:
					bloqRootTransform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
					break;
				case NoteCutDirection.Up:
					bloqRootTransform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 180f));
					break;
				case NoteCutDirection.Left:
					bloqRootTransform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 270f));
					break;
				case NoteCutDirection.Right:
					bloqRootTransform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 90f));
					break;
				case NoteCutDirection.DownLeft:
					bloqRootTransform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 315f));
					break;
				case NoteCutDirection.DownRight:
					bloqRootTransform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 45f));
					break;
				case NoteCutDirection.UpLeft:
					bloqRootTransform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 225f));
					break;
				case NoteCutDirection.UpRight:
					bloqRootTransform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 135f));
					break;
				case NoteCutDirection.Any:
#if LEGATO_BEFORE_MULTIPLAYER
					bloqRootTransform.localRotation = Quaternion.identity;
					directionImage.sprite = _assetLoader.spr_dot;
#else
					bloqRootTransform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, noteData.cutDirectionAngleOffset));
					if (noteData.gameplayType == NoteData.GameplayType.BurstSliderElement)
					{
						bloqImage.sprite = _assetLoader.spr_slider;
						directionImage.sprite = _assetLoader.spr_slider_dots;
					}
					else
					{
						directionImage.sprite = _assetLoader.spr_dot;
					}
#endif
					break;
			}
		}

		public void SetNoteCutInfo(NoteCutInfo? noteCutInfo) {
			this.noteCutInfo = noteCutInfo;

			if (noteCutInfo != null) {
				NoteCutInfo cutInfo = ((NoteCutInfo)noteCutInfo);
				// Maffs from SliceVisualizer bc I cant even pass calc 2 (https://github.com/m1el/BeatSaber-SliceVisualizer/blob/master/Core/NsvSlicedBlock.cs)
				Vector3 cutDirection = new Vector3(-cutInfo.cutNormal.y, cutInfo.cutNormal.x, 0f);
				float cutAngle = Mathf.Atan2(cutDirection.y, cutDirection.x) * Mathf.Rad2Deg + 270.0f;
				cutAngleImage.enabled = true;
				cutAngleImage.rectTransform.rotation = Quaternion.Euler(new Vector3(0f, 0f, cutAngle));
			} else {
				cutAngleImage.enabled = false;
			}
		}

		public void SetSaberAngle(float angle) {
			saberBgImage.rectTransform.rotation = Quaternion.Euler(new Vector3(0f, 0f, angle - 90f));
		}

		public void SetSaberXPosition(float xPos) {
			saberBgImage.rectTransform.localPosition = new Vector3(xPos, 0.0f, 0.0f);
		}

		public void SetNoteColor(Color color) {
			noteColor = color;
			bloqImage.color = color;
		}

		public void SetSaberColor(Color color) {
			saberColor = color;
			saberBgImage.color = color;
		}

		public void DestroyGroup() {
			Destroy(gameObject);
		}
	}
}
