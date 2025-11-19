// скласти дерево з листочків та квітів

using System;
using System.Collections;
namespace CompositeExample
{
  class MainApp
  {
    static void Main()
    {
      // Create a tree structure
      Component root = new Composite("Tree (Root)");
      root.Add(new Leaf("Leaf A"));
      root.Add(new Leaf("Leaf B"));

      root.Add(new Flower("Flower X"));
      root.Add(new Flower("Flower Y"));

      Component branch = new Composite("Branch (Composite)");
      branch.Add(new Flower("Flower Z"));
      branch.Add(new Leaf("Leaf C"));

      root.Add(branch);

      // Add and remove a flower
      Flower flower = new Flower("Flower W");
      root.Add(flowerW);
      root.Remove(flowerW);
      // Recursively display tree
      root.Display(1);
      // Wait for user
      Console.Read();
    }
  }
  // "Component"
  abstract class Component
  {
    protected string name;
    // Constructor
    public Component(string name)
    {
      this.name = name;
    }

    public abstract void Add(Component c);
    public abstract void Remove(Component c);
    public abstract void Display(int depth);
  }
  // "Composite"
  class Composite : Component
  {
    private ArrayList children = new ArrayList();
    // Constructor
    public Composite(string name)
        : base(name)
    {
    }

    public override void Add(Component component)
    {
      children.Add(component);
    }

    public override void Remove(Component component)
    {
      children.Remove(component);
    }

    public override void Display(int depth)
    {
      Console.WriteLine(new String('-', depth) + name);

      // Recursively display child nodes
      foreach (Component component in children)
      {
        component.Display(depth + 2);
      }
    }
  }

  // "Leaf"
  class Leaf : Component
  {
    // Constructor
    public Leaf(string name)
        : base(name)
    {
    }

    public override void Add(Component c)
    {
      Console.WriteLine("Cannot add to a leaf");
    }

    public override void Remove(Component c)
    {
      Console.WriteLine("Cannot remove from a leaf");
    }

    public override void Display(int depth)
    {
      Console.WriteLine(new String('-', depth) + name);
    }

  }
  class Flower : Component
  {
    // Constructor
    public Flower(string name)
        : base(name)
    {
    }

    public override void Add(Component c)
    {
      Console.WriteLine("Cannot add to a flower");
    }

    public override void Remove(Component c)
    {
      Console.WriteLine("Cannot remove from a flower");
    }

    public override void Display(int depth)
    {
      Console.WriteLine(new String('-', depth) + name);
    }
  }
}