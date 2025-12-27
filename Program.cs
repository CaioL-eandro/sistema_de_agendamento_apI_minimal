
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var consultas = new List<Agendamento>();
app.MapPost("/agendamentos", (CreateAgendamentoRequest req) =>
{    
    var  tiposPermitidos = new []{"Consulta","Entrega","Reunião"};
    var dataHoje = DateTime.Now;
    var jaExiste = consultas.Any(c=>c.DataHora ==req.DataHora && c.PacienteId==req.PacienteId);
    if (jaExiste)
    {
        return Results.BadRequest("Já existe um agendamento para esse cliente nesse horário");
    }
    if(req.DataHora < dataHoje)
    {
        return Results.BadRequest("Não é possivel agendar datas do passado.");
    }
    if(string.IsNullOrWhiteSpace(req.Tipo))
    {
        return Results.BadRequest("E obrigatório informar o tipo de consulta");
    }
    if(!tiposPermitidos.Contains(req.Tipo))
    {
        return Results.BadRequest("Opção inválida.Escolha:consulta,entrega ou reunião");
    }
    var novoId = consultas.Any()? consultas.Max(c=>c.Id)+1:1;
    var consulta = new Agendamento
    {
        Id = novoId,
        PacienteId = req.PacienteId,
        DataHora = req.DataHora,
        Tipo = req.Tipo,
        Status="Agendado"
    };
    consultas.Add(consulta);
    return Results.Created($"/agendamentos/{consulta.Id}",consulta);
});

app.Run();
 
class Agendamento
{
    public int Id {get;set;}
    public int PacienteId {get;set;}
    public DateTime DataHora {get;set;}
    public string Tipo{get;set;}="";
    public string Status {get;set;}="Agendado";
}
public record CreateAgendamentoRequest ( int PacienteId, DateTime DataHora,string Tipo);