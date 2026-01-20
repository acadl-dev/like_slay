namespace like_slay.Models {
    public class Jogador : PersonagemBase
    {
        public Jogador(string nome)
        : base(nome, 100, 5) { }

    public override int Atacar()
    {
        return Random.Shared.Next(10, 20);
    }
        
    }
}