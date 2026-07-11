using Xunit;
using task05;

public class TestClass
{
    public int PublicField;
    private string _privateField;
    public int Property { get; set; }

    public void Method() { }
}
public class ParametersClass
{
    public string Meth(int a, int b)
    {
        return "тест для второго метода";
    }
}

[Serializable]
public class AttributedClass { }

public class ClassAnalyzerTests
{
    [Fact]
    public void GetPublicMethods_ReturnsCorrectMethods() //1
    {
        var analyzer = new ClassAnalyzer(typeof(TestClass));
        var methods = analyzer.GetPublicMethods();

        Assert.Contains("Method", methods);
    }

    [Fact]
    public void GetMethodParams_ReturnsCorrectParams() //2
    {
        var analyzer = new ClassAnalyzer(typeof(ParametersClass));

        var result = analyzer.GetMethodParams("Meth").ToList();

        Assert.Equal(3, result.Count); 

        Assert.Equal("String Meth", result[0]);
    }

    [Fact]
    public void GetAllFields_IncludesPrivateFields() //3
    {
        var analyzer = new ClassAnalyzer(typeof(TestClass));
        var fields = analyzer.GetAllFields();

        Assert.Contains("_privateField", fields);
    }
    [Fact]
    public void GetAllProperties() //4
    {
        var analyser = new ClassAnalyzer(typeof(TestClass));
        var Properties = analyser.GetProperties().ToList();

        Assert.Contains("Property", Properties);

        Assert.DoesNotContain("PublicField", Properties);
        Assert.DoesNotContain("_privateField", Properties);
    }
    [Fact]
    public void GetHasAttribute_ReturnsTrueForExistingAttribute()
    { 
        var analyser = new ClassAnalyzer(typeof(AttributedClass));
        var result = analyser.HasAttribute<SerializableAttribute>();

        Assert.True(result);
    }
}