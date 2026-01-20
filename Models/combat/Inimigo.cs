public class Inimigo : PersonagemBase
{
   public Inimigo(string nome)
        : base(nome, 80, 3) { }

    public override int Atacar()
    {
        return Random.Shared.Next(8, 15);
    }
}