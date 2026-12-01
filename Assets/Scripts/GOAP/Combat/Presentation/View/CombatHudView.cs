using Lucky38.Combat.Contracts.View;
using UnityEngine;
using Zenject;

namespace Lucky38.Combat.Presentation.View
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Combat/Hud View")]
    public sealed class CombatHudView : MonoBehaviour
    {
        private ICombatRead _read;

        [Inject]
        public void Construct(ICombatRead read)
        {
            _read = read;
        }

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(490f, 12f, 420f, 220f), GUI.skin.box);
            GUILayout.Label("Бой");
            if (_read == null)
            {
                GUILayout.Label("Нужен GameObjectContext и CombatActorContext.");
                GUILayout.EndArea();
                return;
            }

            CombatReadSnapshot session = _read.Capture();
            GUILayout.Label(session.Running ? "Цикл идёт" : "Ожидание");
            GUILayout.Label("Цель: " + (string.IsNullOrEmpty(session.GoalName) ? "—" : session.GoalName));
            GUILayout.Label("Действие: " + (string.IsNullOrEmpty(session.ActionName) ? "—" : session.ActionName));
            GUILayout.Label("План: " + (string.IsNullOrEmpty(session.PlanText) ? "—" : session.PlanText));
            GUILayout.Label(
                "Враг " + (session.HasEnemy ? "есть" : "нет")
                + "   Дистанция " + (session.InRange ? "удар" : "далеко")
                + "   Пауза " + (session.CoolingDown ? "да" : "нет")
                + "   Лёд " + (session.Frozen ? "да" : "нет"));
            if (session.EnemyDead) GUILayout.Label("Враг мёртв");
            GUILayout.Label("F — заморозить на 1.5 с");
            GUILayout.EndArea();
        }
    }
}
