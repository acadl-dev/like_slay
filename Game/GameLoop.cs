//Regras do jogo:
namespace like_slay.Models {
    public class Combate
    {
        private readonly Jogador _jogador;
        private readonly Inimigo _inimigo;

        public Combate(Jogador jogador, Inimigo inimigo)
        {
            _jogador = jogador;
            _inimigo = inimigo;
        }

        public void Iniciar()
        {
            while (_jogador.EstaVivo && _inimigo.EstaVivo)
            {
                TurnoJogador();
                if (_inimigo.EstaVivo)
                    TurnoInimigo();
            }

            Console.WriteLine(
                _jogador.EstaVivo ? "Você venceu!" : "Você foi derrotado!"
            );
        }
    }
}
