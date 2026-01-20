public abstract class PersonagemBase // Será utilizado como base para os personagens, nunca será instanciada
{
    public string Nome { get; set; }
   public int HealthPoints { get; private set; }
    public int Bloqueio { get; protected set; }

    public bool EstaVivo => HealthPoints > 0;

    //Método construtor
    protected PersonagemBase (string nome, int healthPoints, int bloqueio)
    {
        Nome = nome;
        HealthPoints = healthPoints;
        Bloqueio = bloqueio;
    }


    public virtual void ReceberDano(int dano)
    {
        int danoFinal = Math.Max(dano - Bloqueio, 0);
        HealthPoints = Math.Max(HealthPoints - danoFinal, 0);
    }

    protected void Curar(int valor)
    {
        HealthPoints += valor;
    }

    public abstract int Atacar(); //Polimorfismo: abstrato, a classe filha que vai escolher como definir isso

}