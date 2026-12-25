namespace Examples.Capabilities;

#region taxonomy
public abstract class Animal;
public abstract class Bird : Animal;        // wings, feathers, eggs
public abstract class Insect : Animal;      // six legs
#endregion

#region abilities
public interface IFlying;
public interface ICarnivore;

public class Ostrich : Bird;
public class Eagle : Bird, IFlying, ICarnivore;
public class Bee : Insect, IFlying;
public class Flea : Insect, ICarnivore;
#endregion
