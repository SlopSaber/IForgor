using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
#if LEGATO_EARLY_STANDARD_MAPS
#nullable enable annotations
#elif LEGATO_BEFORE_MULTIPLAYER
#nullable enable annotations
using CutNoteController = INoteController;
#else
using CutNoteController = NoteController;
#endif

namespace IForgor.Recorders
{
	internal class NoteRecorder : IInitializable, IDisposable
	{
#if LEGATO_EARLY_STANDARD_MAPS
		private readonly ScoreController _scoreController;
#else
		private readonly BeatmapObjectManager _beatmapObjectManager;
#endif

		public NoteData noteAData;
		public NoteData noteBData;
		public NoteCutInfo? noteACutInfo;
		public NoteCutInfo? noteBCutInfo;

#if LEGATO_EARLY_STANDARD_MAPS
		public NoteRecorder(ScoreController scoreController) {
			_scoreController = scoreController;
		}
#else
		public NoteRecorder(BeatmapObjectManager beatmapObjectManager) {
			_beatmapObjectManager = beatmapObjectManager;
		}
#endif

		public void Initialize() {
			noteAData = null;
			noteBData = null;
			noteACutInfo = null;
			noteBCutInfo = null;

#if LEGATO_EARLY_STANDARD_MAPS
			_scoreController.noteWasCutEvent += OnNoteWasCut;
			_scoreController.noteWasMissedEvent += OnNoteWasMissed;
#else
			_beatmapObjectManager.noteWasCutEvent += OnNoteWasCut;
			_beatmapObjectManager.noteWasMissedEvent += OnNoteWasMissed;
#endif
		}

		public void Dispose() {
#if LEGATO_EARLY_STANDARD_MAPS
			_scoreController.noteWasCutEvent -= OnNoteWasCut;
			_scoreController.noteWasMissedEvent -= OnNoteWasMissed;
#else
			_beatmapObjectManager.noteWasCutEvent -= OnNoteWasCut;
			_beatmapObjectManager.noteWasMissedEvent -= OnNoteWasMissed;
#endif
		}

#if LEGATO_EARLY_STANDARD_MAPS
		private void OnNoteWasCut(NoteData noteData, NoteCutInfo cut, int multiplier) =>
			ProcessNote(noteData, cut != null && cut.saberTypeOK ? cut : null);

		private void OnNoteWasMissed(NoteData noteData, int multiplier) => ProcessNote(noteData, null);
#else
#if LEGATO_BEFORE_MULTIPLAYER
		private void OnNoteWasCut(CutNoteController noteController, NoteCutInfo noteCutInfo) {
#else
		private void OnNoteWasCut(CutNoteController noteController, in NoteCutInfo noteCutInfo) {
#endif
			ProcessNote(noteController.noteData, noteCutInfo.saberTypeOK ? noteCutInfo : null);
		}
		private void OnNoteWasMissed(CutNoteController noteController) {
			ProcessNote(noteController.noteData, null);
		}
#endif

		private void ProcessNote(NoteData noteData, NoteCutInfo? noteCutInfo) {
			if (noteData == null) return;
#if LEGATO_BEFORE_MULTIPLAYER
			if (noteData.noteType == NoteType.NoteA)
#else
			if (noteData.colorType == ColorType.ColorA)
#endif
			{
				noteAData = noteData;
				noteACutInfo = noteCutInfo;
			}
#if LEGATO_BEFORE_MULTIPLAYER
			else if (noteData.noteType == NoteType.NoteB)
#else
			else if (noteData.colorType == ColorType.ColorB)
#endif
			{
				noteBData = noteData;
				noteBCutInfo = noteCutInfo;
			}
		}
	}
}
