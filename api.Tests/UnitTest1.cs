namespace api.Tests;

public class UnitTest1
{
    [Fact]
    public void ProductoConPrecioNegativo_NoEsValido()
    {
        // Arrange
        var producto = new ProductoNuevo("prueba", -10, 20);
        
        // Act
        var resultado = producto.EsValido();

        // Assert
        Assert.False(resultado);
    }
    
    [Fact]
    public void NombreVacio_NoEsValido()
    {
        // Arrange
        var producto = new ProductoNuevo("", 10, 20);
        
        // Act
        var resultado = producto.EsValido();

        // Assert
        Assert.False(resultado);
    }
    
    [Fact]
    public void PrecioCero_NoEsValido()
    {
        // Arrange
        var producto = new ProductoNuevo("prueba", 0, 20);
        
        // Act
        var resultado = producto.EsValido();

        // Assert
        Assert.False(resultado);
    }
    
    [Fact]
    public void StockNegativo_NoEsValido()
    {
        // Arrange
        var producto = new ProductoNuevo("prueba", 10, -20);
        
        // Act
        var resultado = producto.EsValido();

        // Assert
        Assert.False(resultado);
    }
    
    [Fact]
    public void StockCero_EsValido()
    {
        // Arrange
        var producto = new ProductoNuevo("prueba", 10, 0);
        
        // Act
        var resultado = producto.EsValido();

        // Assert
        Assert.True(resultado);
    }
    
    [Fact]
    public void ProductoValido()
    {
        // Arrange
        var producto = new ProductoNuevo("prueba", 10, 20);
        
        // Act
        var resultado = producto.EsValido();

        // Assert
        Assert.True(resultado);
    }
}