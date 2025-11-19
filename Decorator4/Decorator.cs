using System;
namespace Decorator.Examples
{
  class MainApp
  {
    static void Main()
    {
      // Create ConcreteComponent and two Decorators
      Furtree c = new Furtree();
      ToyDecoratorA d1 = new ToyDecoratorA();
      GarlandDecoratorB d2 = new GarlandDecoratorB();

      // Link decorators
      d1.SetComponent(c);
      d2.SetComponent(d1);

      d2.Operation();

      // Wait for user
      Console.Read();
    }
  }
  // "Component"
  abstract class Tree
  {
    public abstract void Operation()
    {
      Console.Write("tree");
    }
  }

  // "ConcreteComponent"
  class Furtree : Tree
  {
    public override void Operation()
    {
      Console.WriteLine("Furtree.Operation()");
    }
  }
  // "Decorator"
  abstract class Decorator : Tree
  {
    protected Tree component;

    public void SetComponent(Tree component)
    {
      this.component = component;
    }
    public override void Operation()
    {
      if (component != null)
      {
        component.Operation();
      }
    }
  }

  // "ConcreteDecoratorA"
  class ToyDecoratorA : Decorator
  {
    private string toy1 = "bauble";
    private string toy2 = "star";

    public override void Operation()
    {
      base.Operation();
      Console.WriteLine("ToyDecoratorA.Operation()");
    }
  }

  // "ConcreteDecoratorB" 
  class GarlandDecoratorB : Decorator
  {
    public override void Operation()
    {
      base.Operation();
      Glow();
    }
    void Glow()
    {
      Console.WriteLine("GarlandDecoratorB.Operation()");
    }
  }
}
