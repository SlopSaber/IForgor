using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
#if LEGATO_BEFORE_MULTIPLAYER
#nullable enable annotations
using CutNoteController = INoteController;
#else
using CutNoteController = NoteController;
#endif

namespace IForgor.Recorders
{
	internal class NoteRecorder : IInitializable, IDisposable
	{
		private readonly BeatmapObjectManager _beatmapObjectManager;

		public NoteData noteAData;
		public NoteData noteBData;
		public NoteCutInfo? noteACutInfo;
		public NoteCutInfo? noteBCutInfo;

		public NoteRecorder(BeatmapObjectManager beatmapObjectManager) {
			_beatmapObjectManager = beatmapObjectManager;
		}

		public void Initialize() {
			noteAData = null;
			noteBData = null;
			noteACutInfo = null;
			noteBCutInfo = null;

			_beatmapObjectManager.noteWasCutEvent += OnNoteWasCut;
			_beatmapObjectManager.noteWasMissedEvent += OnNoteWasMissed;
		}

		public void Dispose() {
			_beatmapObjectManager.noteWasCutEvent -= OnNoteWasCut;
			_beatmapObjectManager.noteWasMissedEvent -= OnNoteWasMissed;
		}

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
