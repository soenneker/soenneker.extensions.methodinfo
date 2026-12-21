
namespace Soenneker.Extensions.MethodInfo.Tests;

public class MethodInfoExtensionTests
{
    [Test]
    public void Test()
    { 
        
    }

    [Test]
    public void Extracts_property_and_ordinary_method_names()
    {
        var getter = typeof(string).GetProperty(nameof(string.Length))!.GetMethod!;
        var ordinary = typeof(string).GetMethod(nameof(string.ToUpperInvariant), System.Type.EmptyTypes)!;
        if (getter.ToOriginalMemberName() != "Length" || getter.ToOriginalMemberName() != "Length" ||
            ordinary.ToOriginalMemberName() != "ToUpperInvariant")
            throw new System.InvalidOperationException();
    }
}
