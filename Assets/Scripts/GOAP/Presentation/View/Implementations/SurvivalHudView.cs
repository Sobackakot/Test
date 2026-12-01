using Lucky38.Survival.Contracts.Agent;
using Lucky38.Survival.Contracts.Config;
using Lucky38.Survival.Contracts.Inventory;
using Lucky38.Survival.Contracts.View;
using Lucky38.Survival.Contracts.World;
using UnityEngine;
using Zenject;

namespace Lucky38.Survival.Presentation.View
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Survival/Hud View")]
    public sealed class SurvivalHudView : MonoBehaviour
    {
        private ISurvivalSessionRead _read;
        private ISurvivalCommandGateway _gateway;
        private ISurvivalBalanceProvider _balance;

        [Inject]
        public void Construct(ISurvivalSessionRead read, ISurvivalCommandGateway gateway, ISurvivalBalanceProvider balance)
        {
            _read = read;
            _gateway = gateway;
            _balance = balance;
        }

        private void OnGUI()
        {
            const float width = 460f;
            GUILayout.BeginArea(new Rect(12f, 12f, width, Screen.height - 24f), GUI.skin.box);
            GUILayout.Label("Выживание");
            if (_read == null || _gateway == null || _balance == null)
            {
                GUILayout.Label("Нужен GameObjectContext и SurvivalAgentContext.");
                GUILayout.EndArea();
                return;
            }

            SurvivalSessionSnapshot session = _read.Capture();
            GUILayout.Label(session.IsRunning ? "Цикл идёт" : "Ожидание");
            GUILayout.Label("Голод " + session.Hunger.ToString("0") + "   Жажда " + session.Thirst.ToString("0") + "   Силы " + session.Energy.ToString("0"));
            GUILayout.Label("Сырое " + session.RawFood + "   Готовое " + session.CookedFood + "   Запас " + session.FoodReserve);
            GUILayout.Label("Дрова " + session.Wood + "   Вода " + session.Water + "   Костёр " + session.FireFuel.ToString("0"));
            GUILayout.Label("Цель: " + (string.IsNullOrEmpty(session.GoalName) ? "—" : session.GoalName));
            GUILayout.Label("Действие: " + (string.IsNullOrEmpty(session.ActionName) ? "—" : session.ActionName));
            GUILayout.Label("План: " + (string.IsNullOrEmpty(session.PlanText) ? "—" : session.PlanText));
            GUILayout.Label("Инвентарь: " + FormatItems(session.Items));
            if (session.IsExhausted) GUILayout.Label("Агент истощён");
            if (GUILayout.Button("Перезапуск")) _gateway.Start(_balance.Capture());
            if (!string.IsNullOrEmpty(session.LogText)) GUILayout.Label(session.LogText);
            GUILayout.EndArea();
        }

        private string FormatItems(ItemSnapshot[] items)
        {
            if (items == null || items.Length == 0) return "пусто";
            var builder = new System.Text.StringBuilder();
            for (int i = 0; i < items.Length; i++)
            {
                if (i > 0) builder.Append(", ");
                builder.Append(items[i].Kind);
                builder.Append(" ");
                builder.Append(items[i].Durability.ToString("0"));
            }
            return builder.ToString();
        }
    }
}
