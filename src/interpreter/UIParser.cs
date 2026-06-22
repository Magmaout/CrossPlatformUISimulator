namespace CrossPlatformUISimulator.Interpreter {
    public sealed class UIParser {
        private string _text = string.Empty;
        private int _position;

        public IExpression Parse(string script) {
            ArgumentException.ThrowIfNullOrWhiteSpace(script);
            _text = script;
            _position = 0;
            IExpression select = ParseSelect();
            Skip();
            Expect("EXECUTE");
            List<IExpression> actions = [ParseAction()];
            while (TryRead("->")) {
                actions.Add(ParseAction());
            }

            Skip();
            if (_position != _text.Length) {
                throw Error("end of script");
            }

            return new ChainExpression([select, .. actions]);
        }

        private IExpression ParseSelect() {
            Expect("SELECT");
            Skip();
            Expect("<");
            string selector = ReadUntil('>');
            Expect(">");
            IExpression? predicate = null;
            if (TryRead("WHERE")) {
                string property = ReadIdentifier();
                Expect("=");
                string value = TryRead("'") ? ReadUntilAndConsume('\'') : ReadIdentifier();
                predicate = new PredicateExpression(property, value);
            }

            return new SelectExpression(new TypeSelectorExpression(selector), predicate);
        }

        private IExpression ParseAction() {
            Skip();
            string name = ReadIdentifier();
            Expect("(");
            List<string> args = [];
            Skip();
            if (!TryRead(")")) {
                do {
                    Skip();
                    args.Add(TryRead("'") ? ReadUntilAndConsume('\'') : ReadArgument());
                    Skip();
                } while (TryRead(","));
                Expect(")");
            }

            return new ActionExpression(name, args);
        }

        private bool TryRead(string value) {
            Skip();
            if (!_text.AsSpan(_position).StartsWith(value, StringComparison.OrdinalIgnoreCase)) {
                return false;
            }

            _position += value.Length;
            return true;
        }

        private void Expect(string value) {
            if (!TryRead(value)) {
                throw Error(value);
            }
        }

        private string ReadIdentifier() {
            Skip();
            int start = _position;
            while (_position < _text.Length && (char.IsLetterOrDigit(_text[_position]) || _text[_position] == '_')) {
                _position++;
            }

            if (start == _position) {
                throw Error("identifier");
            }

            return _text[start.._position];
        }

        private string ReadArgument() {
            Skip();
            int start = _position;
            while (_position < _text.Length && _text[_position] != ',' && _text[_position] != ')') {
                _position++;
            }

            return _text[start.._position].Trim();
        }

        private string ReadUntil(char terminator) {
            int start = _position;
            while (_position < _text.Length && _text[_position] != terminator) {
                _position++;
            }

            if (_position >= _text.Length) {
                throw Error(terminator.ToString());
            }

            return _text[start.._position];
        }

        private string ReadUntilAndConsume(char terminator) {
            string value = ReadUntil(terminator);
            Expect(terminator.ToString());
            return value;
        }

        private void Skip() {
            while (_position < _text.Length && char.IsWhiteSpace(_text[_position])) {
                _position++;
            }
        }

        private ParseException Error(string expected) =>
            new(_position, expected, _text[Math.Max(0, _position - 10)..Math.Min(_text.Length, _position + 10)]);
    }
}
