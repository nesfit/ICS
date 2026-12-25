namespace Examples.First;

#region dog
public class Dog
{
    private int _age;                       // field: data hidden inside

    public string Breed = "Akita";          // field that everybody can change

    public string Bark() => "Woof!";        // methods: behaviour

    public void HaveBirthday() => _age++;

    public bool IsAdult() => _age >= 2;
}
#endregion
