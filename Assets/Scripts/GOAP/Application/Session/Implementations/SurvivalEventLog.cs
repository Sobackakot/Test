using System.Text;
using Lucky38.Survival.Contracts.Event;

namespace Lucky38.Survival.Application.Session
{
    public sealed class SurvivalEventLog : ISurvivalSessionListener
    {
        private readonly string[] _lines = new string[10];
        private int _head;
        private int _count;

        public void OnSessionEvent(SurvivalEvent data)
        {
            if (data == null || data.Kind == SurvivalEventKind.None) return;
            _lines[_head] = data.SequenceNumber + "  " + data.Message;
            _head = (_head + 1) % _lines.Length;
            if (_count < _lines.Length) _count++;
        }

        public string Dump()
        {
            if (_count == 0) return string.Empty;
            var builder = new StringBuilder();
            int start = _count < _lines.Length ? 0 : _head;
            for (int i = 0; i < _count; i++)
            {
                int index = (start + i) % _lines.Length;
                builder.AppendLine(_lines[index]);
            }
            return builder.ToString();
        }

        public void Clear()
        {
            _head = 0;
            _count = 0;
        }
    }
}
