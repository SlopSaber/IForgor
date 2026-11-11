using System;
using HMUI;
using IForgor.Recorders;
using IPA.Utilities;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace IForgor.UI
{
	internal class PauseUIManager : IInitializable, IDisposable
	{
		private readonly AssetLoader _assetLoader;
		private readonly NoteRecorder _noteRecorder;
		private readonly SaberRecorder _saberRecorder;
		private readonly DiContainer _container;

		private Transform _pauseCanvasTransform;
		private ColorManager _colorManager;
		private PauseController _pauseController;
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
			DiContainer container, [InjectOptional] ColorManager colorManager = null, [InjectOptional] PauseController pauseController = null)
		{
			_assetLoader = assetLoader;
			_noteRecorder = noteRecorder;
			_saberRecorder = saberRecorder;
			_container = container;
			_colorManager = colorManager;
			_pauseController = pauseController;
		}
		
		public void Initialize() {
			if (_disposed || _initializationAttempted) return;
			_initializationAttempted = true;
			try {
				if (_pauseController == null || _colorManager == null) {
					DisablePanel("PauseController or ColorManager is unavailable");
					return;
				}
				if (_assetLoader == null || _noteRecorder == null || _saberRecorder == null || _container == null) {
					DisablePanel("IForgor panel dependencies are unavailable");
					return;
				}
				var pauseMenu = _pauseController.GetField<PauseMenuManager, PauseController>("_pauseMenuManager");
				if (pauseMenu == null) {
					DisablePanel("the current PauseController has no PauseMenuManager");
					return;
				}
				_pauseCanvasTransform = pauseMenu.transform.Find("Wrapper/MenuWrapper/Canvas");
				if (_pauseCanvasTransform == null) {
					DisablePanel("the pause menu is missing Wrapper/MenuWrapper/Canvas");
					return;
				}
				var nativeBackground = _pauseCanvasTransform.Find("MainBar/LevelBarSimple/BG");
				var nativeImage = nativeBackground != null ? nativeBackground.GetComponent<ImageView>() : null;
				if (nativeImage == null || nativeImage.sprite == null) {
					DisablePanel("the pause menu is missing Canvas/MainBar/LevelBarSimple/BG or its ImageView sprite");
					return;
				}
				CreateUIElements(nativeImage.sprite);
				_pauseController.didPauseEvent += OnPause;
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
			_uiContainer = new GameObject("IFUIContainer", typeof(RectTransform));
			_uiContainer.SetActive(false);
			RectTransform uiContainer = _uiContainer.GetComponent<RectTransform>();
			uiContainer.SetParent(_pauseCanvasTransform, false);
			uiContainer.localScale = Vector3.one;
			uiContainer.localPosition = Vector3.zero;
			uiContainer.sizeDelta = new Vector2(3.0f, 10.0f);

			var backgroundObject = new GameObject("IFUIBackground", typeof(RectTransform));
			backgroundObject.transform.SetParent(uiContainer.transform, false);
			ImageView background = backgroundObject.AddComponent<ImageView>();
			background.rectTransform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
			background.rectTransform.localPosition = new Vector3(0.0f, 14.0f, 0.0f);
			background.rectTransform.sizeDelta = new Vector2(40.0f, 10.0f);
			background.sprite = spr_RoundRect10;
			background.type = Image.Type.Sliced;
			background.color = new Color(0.125f, 0.125f, 0.125f, 0.75f);
			background.material = _assetLoader.mat_UINoGlow;
			background.SetField<ImageView, float>("_skew", 0.18f);
			background.SetAllDirty();

			var groupAObject = new GameObject("IFUIBloq_TypeA");
			groupAObject.transform.SetParent(background.transform, false);
			groupA = _container.InstantiateComponent<UIGroup>(groupAObject);
			var groupBObject = new GameObject("IFUIBloq_TypeB");
			groupBObject.transform.SetParent(background.transform, false);
			groupB = _container.InstantiateComponent<UIGroup>(groupBObject);

			groupA.Initialize();
			groupB.Initialize();

			groupA.SetNoteColor(_colorManager.ColorForType(ColorType.ColorA));
			groupB.SetNoteColor(_colorManager.ColorForType(ColorType.ColorB));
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

		private void OnPause() {
			if (_disposed || !_subscribed) return;
			if (_pauseController == null || _colorManager == null || _pauseCanvasTransform == null || _uiContainer == null || groupA == null || groupB == null) {
				DisablePanel("a required pause manager or IForgor panel object was destroyed");
				return;
			}
			try {
				UpdatePauseUI();
			}
			catch (Exception exception) {
				DisablePanel("panel update failed: " + exception.Message);
			}
		}

		private void UpdatePauseUI() {
			if (_noteRecorder.noteAData != null) {
				if (_groupANullified && _colorManager != null) {
					groupA.SetNoteColor(_colorManager.ColorForType(ColorType.ColorA));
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
					groupB.SetNoteColor(_colorManager.ColorForType(ColorType.ColorB));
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
				try {
					if (!ReferenceEquals(_pauseController, null)) _pauseController.didPauseEvent -= OnPause;
				}
				catch (Exception exception) { WarnOnce("could not detach the panel callback: " + exception.Message); }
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
