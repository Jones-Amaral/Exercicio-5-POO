class Veiculo
{
    public static int totalVeiculos = 0;
    private string placa;
    private string modelo;
    private int horaEntrada;
    private bool estacionado;

    public Veiculo(string modelo, string placa, int horaEntrada)
    {
        this.placa = placa;
        this.modelo = modelo;
        this.horaEntrada = horaEntrada;
        estacionado = true;
        totalVeiculos++;
    }
    public string getPlaca()
    {
        return this.placa;
    }
    public string getModelo()
    {
        return this.modelo;
    }
    public int getHoraEntrada()
    {
        return this.horaEntrada;
    }
    public bool getStatus()
    {
        return this.estacionado;
    }

    public void setModelo(string modelo)
    {
        this.modelo = modelo;
    }
    public void setPlaca(string placa)
    {
        this.placa = placa;
    }
    public void setHoraEntrada(int horaEntrada)
    {
        this.horaEntrada = horaEntrada;
    }
    public static void registrarSaida(string modelo, string placa, Veiculo[] v)
    {
        foreach (Veiculo x in v)
        {
            if (x != null && x.placa == placa && x.modelo == modelo)
            {
                x.estacionado = false;
            }
        }
    }
    public void mostrarDados()
    {
        System.Console.Write($"\nO veículo {getModelo()} de placa {getPlaca()} chegou às {getHoraEntrada()} e ");
        if (getStatus())
            System.Console.Write("está estacionado");
        else
            System.Console.Write("não está estacionado mais");
    }

    public static void qntCarros()
    {
        System.Console.WriteLine(totalVeiculos + " carros foram estacionados até o momento.");
    }
}
class Program
{
    static void Main()
    {
        int op = 10000;
        Veiculo[] estacionamento = new Veiculo[10];
        Veiculo carro;
        string modelo, placa;
        int horaEntrada;

        Console.Clear();
        do
        {
            System.Console.WriteLine("-----------------------------------------------------");
            System.Console.WriteLine("\n1) Estacionar Carro\n2) Mostrar todos veículos\n3) Registrar Saída\n4) Mostrar quantos carros já foram cadastrados\n0) Encerrar programa\n");
            op = int.Parse(Console.ReadLine());
            switch (op)
            {
                case 1:
                    System.Console.WriteLine("Insira o modelo do carro");
                    modelo = Console.ReadLine();
                    System.Console.WriteLine("Insira a placa do carro");
                    placa = Console.ReadLine();
                    System.Console.WriteLine("Insira a hora que o carro entrou");
                    horaEntrada = int.Parse(Console.ReadLine());
                    carro = new Veiculo(modelo, placa, horaEntrada);
                    estacionamento[Veiculo.totalVeiculos - 1] = carro;
                    break;
                case 2:
                    if (estacionamento.Length > 0)
                        foreach (Veiculo x in estacionamento)
                        {
                            if (x != null)
                                x.mostrarDados();
                        }
                    else
                        System.Console.WriteLine("Não há carros no estacionamento!");
                    System.Console.WriteLine("");
                    break;
                case 3:
                    System.Console.WriteLine("Insira o modelo do carro");
                    modelo = Console.ReadLine();
                    System.Console.WriteLine("Insira a placa do carro");
                    placa = Console.ReadLine();
                    if (estacionamento.Length > 0)
                        Veiculo.registrarSaida(modelo, placa, estacionamento);
                    else
                        System.Console.WriteLine("Não há carros no estacionamento!");
                    break;
                case 4:
                    Veiculo.qntCarros();
                    break;
                case 0:
                    System.Console.WriteLine("Encerrando...");
                    break;
                default:
                    System.Console.WriteLine("Insira uma opção válida");
                    break;

            }
        } while (op != 0);
    }
}