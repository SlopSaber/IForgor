using System;
using Legato.Presentation;
using IForgor.Recorders;
using IPA.Utilities;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
#if LEGATO_EARLY_STANDARD_MAPS
using SiraUtil.Affinity;
using SaberType = Saber.SaberType;
#endif
#if LEGATO_BEFORE_MULTIPLAYER
using PauseImage = UnityEngine.UI.Image;
#else
using PauseImage = HMUI.ImageView;
#endif

namespace IForgor.UI
{
	internal class PauseUIManager : IInitializable, IDisposable
#if LEGATO_EARLY_STANDARD_MAPS
		, IAffinity
#endif
	{
		private readonly AssetLoader _assetLoader;
		private readonly NoteRecorder _noteRecorder;
		private readonly SaberRecorder _saberRecorder;
		private readonly DiContainer _container;

		private Transform _pauseCanvasTransform;
#if LEGATO_BEFORE_MULTIPLAYER
		private RectTransform _legacyTitle;
#endif
		private ColorManager _colorManager;
#if LEGATO_EARLY_STANDARD_MAPS
		private readonly PauseMenuManager _pauseMenu;
#else
		private PauseController _pauseController;
#endif
		private GameObject _uiContainer;
		private bool _initializationAttempted;
		private bool _subscribed;
		private bool _disposed;
		private bool _warningLogged;

		private bool _groupANullified = true;
		private bool _groupBNullified = true;

		public UIGroup groupA;
		public UIGroup groupB;

		public PauseUIManager(AssetLoader assetLoader, NoteRecorder noteRecorder, SaberRecorder saberRecorder,
#if LEGATO_EARLY_STANDARD_MAPS
			DiContainer container, [InjectOptional] ColorManager colorManager = null, [InjectOptional] PauseMenuManager pauseMenu = null)
#else
			DiContainer container, [InjectOptional] ColorManager colorManager = null, [InjectOptional] PauseController pauseController = null)
#endif
		{
			_assetLoader = assetLoader;
			_noteRecorder = noteRecorder;
			_saberRecorder = saberRecorder;
			_container = container;
			_colorManager = colorManager;
#if LEGATO_EARLY_STANDARD_MAPS
			_pauseMenu = pauseMenu;
#else
			_pauseController = pauseController;
#endif
		}
		
		public void Initialize() {
			if (_disposed || _initializationAttempted) return;
			_initializationAttempted = true;
			try {
#if LEGATO_EARLY_STANDARD_MAPS
				if (_pauseMenu == null || _colorManager == null) {
					DisablePanel("the native pause menu or color manager is unavailable");
					return;
				}
#else
				if (_pauseController == null || _colorManager == null) {
					DisablePanel("PauseController or ColorManager is unavailable");
					return;
				}
#endif
				if (_assetLoader == null || _noteRecorder == null || _saberRecorder == null || _container == null) {
					DisablePanel("IForgor panel dependencies are unavailable");
					return;
				}
#if LEGATO_EARLY_STANDARD_MAPS
				var pauseMenu = _pauseMenu;
#else
				var pauseMenu = PauseMenuLayout.GetManager(_pauseController);
				if (pauseMenu == null) {
					DisablePanel("the current PauseController has no PauseMenuManager");
					return;
				}
#endif
#if LEGATO_BEFORE_MULTIPLAYER
				var (title, _) = PauseMenuLayout.LegacyLabels(pauseMenu);
				var (_, _, resume) = PauseMenuLayout.LegacyButtons(pauseMenu);
				_legacyTitle = title != null ? title.rectTransform : null;
				var canvas = PauseMenuLayout.ParentCanvas(title) ?? PauseMenuLayout.ParentCanvas(resume);
				if (canvas == null || _assetLoader.PauseBackground == null) {
					DisablePanel("the original pause canvas or overlay sprite is unavailable");
					return;
				}
				_pauseCanvasTransform = canvas.transform;
				CreateUIElements(_assetLoader.PauseBackground);
#else
				_pauseCanvasTransform = PauseMenuLayout.FindCanvas(pauseMenu);
				if (_pauseCanvasTransform == null) {
					DisablePanel("the pause menu is missing Wrapper/MenuWrapper/Canvas");
					return;
				}
				var nativeImage = PauseMenuLayout.FindBackground(_pauseCanvasTransform);
				if (nativeImage == null || nativeImage.sprite == null) {
					DisablePanel("the pause menu is missing Canvas/MainBar/LevelBarSimple/BG or its ImageView sprite");
					return;
				}
				CreateUIElements(nativeImage.sprite);
#endif
#if !LEGATO_EARLY_STANDARD_MAPS
				_pauseController.didPauseEvent += OnPause;
#endif
				_subscribed = true;
			}
			catch (Exception exception) {
				DisablePanel("panel creation failed: " + exception.Message);
			}
		}

		public void Dispose() {
			if (_disposed) return;
			_disposed = true;
			CleanupPanel();
		}

		private void CreateUIElements(Sprite spr_RoundRect10) {
			_uiContainer = new GameObject("IFUIContainer", typeof(RectTransform)) { layer = _pauseCanvasTransform.gameObject.layer };
			_uiContainer.SetActive(false);
			RectTransform uiContainer = _uiContainer.GetComponent<RectTransform>();
			uiContainer.SetParent(_pauseCanvasTransform, false);
			uiContainer.localScale = Vector3.one;
			uiContainer.localPosition = Vector3.zero;
			uiContainer.sizeDelta = new Vector2(3.0f, 10.0f);

			var backgroundObject = new GameObject("IFUIBackground", typeof(RectTransform)) { layer = uiContainer.gameObject.layer };
			backgroundObject.transform.SetParent(uiContainer.transform, false);
			PauseImage background = backgroundObject.AddComponent<PauseImage>();
			background.raycastTarget = false;
			background.rectTransform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
#if LEGATO_BEFORE_MULTIPLAYER
			background.rectTransform.localPosition = Vector3.zero;
			background.type = Image.Type.Simple;
#else
			background.rectTransform.localPosition = new Vector3(0.0f, 14.0f, 0.0f);
			background.type = Image.Type.Sliced;
#endif
			background.rectTransform.sizeDelta = new Vector2(40.0f, 10.0f);
			background.sprite = spr_RoundRect10;
			background.color = new Color(0.125f, 0.125f, 0.125f, 0.75f);
			background.material = _assetLoader.mat_UINoGlow;
#if !LEGATO_BEFORE_MULTIPLAYER
			background.SetField<PauseImage, float>("_skew", 0.18f);
#endif
			background.SetAllDirty();

			var groupAObject = new GameObject("IFUIBloq_TypeA");
			groupAObject.transform.SetParent(background.transform, false);
			groupA = _container.InstantiateComponent<UIGroup>(groupAObject);
			var groupBObject = new GameObject("IFUIBloq_TypeB");
			groupBObject.transform.SetParent(background.transform, false);
			groupB = _container.InstantiateComponent<UIGroup>(groupBObject);

			groupA.Initialize();
			groupB.Initialize();

			groupA.SetNoteColor(NoteColor(false));
			groupB.SetNoteColor(NoteColor(true));
			groupA.SetSaberColor(_colorManager.ColorForSaberType(SaberType.SaberA));
			groupB.SetSaberColor(_colorManager.ColorForSaberType(SaberType.SaberB));

			groupA.SetSaberXPosition(-9.0f);
			groupB.SetSaberXPosition(9.0f);

			Transform groupATransform  = groupA.transform;
			groupATransform.SetParent(background.transform, false);
			groupATransform.localPosition = new Vector3(-5.0f, 0.0f, 0.0f);
			Transform groupBTransform  = groupB.transform;
			groupBTransform.SetParent(background.transform, false);
			groupBTransform.localPosition = new Vector3(5.0f, 0.0f, 0.0f);
			_uiContainer.SetActive(true);
		}

		private Color NoteColor(bool right) =>
#if LEGATO_BEFORE_MULTIPLAYER
			_colorManager.ColorForNoteType(right ? NoteType.NoteB : NoteType.NoteA);
#else
			_colorManager.ColorForType(right ? ColorType.ColorB : ColorType.ColorA);
#endif

#if LEGATO_EARLY_STANDARD_MAPS
		[AffinityPostfix]
		[AffinityPatch(typeof(PauseMenuManager), nameof(PauseMenuManager.ShowMenu))]
		private void OnNativePause(PauseMenuManager __instance)
		{
			if (__instance == _pauseMenu)
				OnPause();
		}
#endif

		private void OnPause() {
			if (_disposed || !_subscribed) return;
			if (
#if !LEGATO_EARLY_STANDARD_MAPS
				_pauseController == null ||
#endif
				_colorManager == null || _pauseCanvasTransform == null || _uiContainer == null || groupA == null || groupB == null) {
				DisablePanel("a required pause manager or IForgor panel object was destroyed");
				return;
			}
			try {
#if LEGATO_BEFORE_MULTIPLAYER
				var titleTop = _legacyTitle != null
					? _pauseCanvasTransform.InverseTransformPoint(_legacyTitle.TransformPoint(0f, _legacyTitle.rect.yMax, 0f)).y
					: 14f;
				_uiContainer.transform.localPosition = new Vector3(0f, titleTop + 9f, 0f);
#endif
				UpdatePauseUI();
			}
			catch (Exception exception) {
				DisablePanel("panel update failed: " + exception.Message);
			}
		}

		private void UpdatePauseUI() {
			if (_noteRecorder.noteAData != null) {
				if (_groupANullified && _colorManager != null) {
					groupA.SetNoteColor(NoteColor(false));
				}
				_groupANullified = false;
				groupA.SetNoteData(_noteRecorder.noteAData);
			} else {
				if (_colorManager != null) {
					groupA.SetNoteColor(Color.gray);
				}
				_groupANullified = true;
			}
			if (_noteRecorder.noteBData != null) {
				if (_groupBNullified && _colorManager != null) {
					groupB.SetNoteColor(NoteColor(true));
				}
				_groupBNullified = false;
				groupB.SetNoteData(_noteRecorder.noteBData);
			} else {
				if (_colorManager != null) {
					groupB.SetNoteColor(Color.gray);
				}
				_groupBNullified = true;
			}

			groupA.SetNoteCutInfo(_noteRecorder.noteACutInfo);
			groupB.SetNoteCutInfo(_noteRecorder.noteBCutInfo);

			_saberRecorder.RecordSaberAngles();
			groupA.SetSaberAngle(_saberRecorder.saberAAngle);
			groupB.SetSaberAngle(_saberRecorder.saberBAngle);
		}

		private void DisablePanel(string reason) {
			WarnOnce(reason);
			CleanupPanel();
		}

		private void WarnOnce(string reason) {
			if (_warningLogged) return;
			_warningLogged = true;
			Plugin.Log?.Warn("IForgor skipped its pause panel for this scene: " + reason +
				". Check other pause-menu mods and include the game version and this warning when reporting the missing panel.");
		}

		private void CleanupPanel() {
			if (_subscribed) {
				_subscribed = false;
#if !LEGATO_EARLY_STANDARD_MAPS
				try {
					if (!ReferenceEquals(_pauseController, null)) _pauseController.didPauseEvent -= OnPause;
				}
				catch (Exception exception) { WarnOnce("could not detach the panel callback: " + exception.Message); }
#endif
			}
			var uiContainer = _uiContainer;
			_uiContainer = null;
			_pauseCanvasTransform = null;
			groupA = null;
			groupB = null;
			if (uiContainer == null) return;
			try { uiContainer.SetActive(false); }
			catch (Exception exception) { WarnOnce("could not hide its panel: " + exception.Message); }
			try { UnityEngine.Object.Destroy(uiContainer); }
			catch (Exception exception) { WarnOnce("could not remove its panel: " + exception.Message); }
		}
	}
}
