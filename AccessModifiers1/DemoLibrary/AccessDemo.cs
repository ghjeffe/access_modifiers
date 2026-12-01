using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoLibrary;

public class AccessDemo
{
  private void Demo()
  {
    PrivateDemo();
  }

  //only accessible within the class
  private void PrivateDemo()
  {
  }

  //accessible within the class and derived classes in the same assembly
  private protected void PrivateProtectedDemo()
  {
  }

  //accessible within the class and derived classes in any assembly
  protected void ProtectedDemo()
  {
  }

  //accessible within the class and derived classes in any assembly
  protected internal void ProtectedInternalDemo()
  {
  }

  //accessible within the same assembly
  internal void InternalDemo()
  {
  }

  //accessible from anywhere
  public void PublicDemo()
  {
  }

}
