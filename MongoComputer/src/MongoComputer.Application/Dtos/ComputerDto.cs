namespace MongoComputer.Application.Dtos;

public class ComputerDto
{
    public long Id { get; set; }
    public string ComputerModel { get; set; }
    public string ComputerBrand { get; set; }
    public string ComputerProcessor { get; set; }
    public int ComputerRam { get; set; }
}
