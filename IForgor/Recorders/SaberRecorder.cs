using UnityEngine;

#if LEGATO_BEFORE_MULTIPLAYER
using IPA.Utilities;
#endif

namespace IForgor.Recorders
{
	internal class SaberRecorder
	{
		private readonly Saber _saberA;
		private readonly Saber _saberB;

		public float saberAAngle = 0.0f;
		public float saberBAngle = 0.0f;

#if LEGATO_EARLY_STANDARD_MAPS
		public SaberRecorder(PlayerController player)
		{
			_saberA = player.leftSaber;
			_saberB = player.rightSaber;
		}
#else
		public SaberRecorder(SaberManager saberManager)
		{
#if LEGATO_BEFORE_MULTIPLAYER
			_saberA = saberManager.GetField<Saber, SaberManager>("_leftSaber");
			_saberB = saberManager.GetField<Saber, SaberManager>("_rightSaber");
#else
			_saberA = saberManager.leftSaber;
			_saberB = saberManager.rightSaber;
#endif
		}
#endif

		public void RecordSaberAngles() {
			RecordSaberAngle(_saberA, out saberAAngle);
			RecordSaberAngle(_saberB, out saberBAngle);
		}

		private static void RecordSaberAngle(Saber saber, out float saberAngle) {
			if (saber == null) {
				saberAngle = 0.0f;
				return;
			}
			Vector3 saberVector = saber.saberBladeTopPos - saber.saberBladeBottomPos;
			saberVector.z = 0;
			saberVector.Normalize();

			saberAngle = Mathf.Atan2(saberVector.y, saberVector.x) * Mathf.Rad2Deg;
		}
	}
}
