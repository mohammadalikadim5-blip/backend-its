namespace SmartDiningSystem.UnitTests;

public class UnitTest1
{
    [Fact]
    public void Team10TrackingDto_DoesNotExposeStatus()
    {
        var propertyNames = typeof(SmartDiningSystem.Application.DTOs.Orders.Team10OrderTrackingListItemDto)
            .GetProperties()
            .Select(property => property.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        Assert.DoesNotContain("Status", propertyNames);
        Assert.DoesNotContain("StatusDisplayName", propertyNames);
    }

    [Fact]
    public void Team10CreatedOrderDto_DoesNotExposeStatus()
    {
        var propertyNames = typeof(SmartDiningSystem.Application.DTOs.TableAccess.Team10CreatedOrderDto)
            .GetProperties()
            .Select(property => property.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        Assert.Contains("OrderId", propertyNames);
        Assert.Contains("ItemsCount", propertyNames);
        Assert.Contains("TotalPrice", propertyNames);
        Assert.DoesNotContain("Status", propertyNames);
        Assert.DoesNotContain("StatusDisplayName", propertyNames);
    }

    [Fact]
    public void TableAccessScanResponse_UsesTeam10CreatedOrderPayload()
    {
        var orderProperty = typeof(SmartDiningSystem.Application.DTOs.TableAccess.TableAccessScanResponseDto)
            .GetProperty("Order");

        Assert.NotNull(orderProperty);
        Assert.Equal(
            typeof(SmartDiningSystem.Application.DTOs.TableAccess.Team10CreatedOrderDto),
            Nullable.GetUnderlyingType(orderProperty.PropertyType) ?? orderProperty.PropertyType);
    }

    [Theory]
    [InlineData(false, true, false, false, "OutOfService")]
    [InlineData(true, false, false, false, "OutOfService")]
    [InlineData(true, true, true, true, "Occupied")]
    [InlineData(true, true, false, true, "Reserved")]
    [InlineData(true, true, false, false, "Available")]
    public void TableAvailabilityResolver_UsesExpectedStatusPrecedence(
        bool isTableActive,
        bool isOrderingEnabled,
        bool hasActiveSession,
        bool hasActiveBooking,
        string expectedStatus)
    {
        var resolver = typeof(SmartDiningSystem.Infrastructure.Services.TableAvailabilityService)
            .GetMethod("ResolveStatus", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);

        Assert.NotNull(resolver);

        var status = resolver.Invoke(null, [isTableActive, isOrderingEnabled, hasActiveSession, hasActiveBooking]);

        Assert.Equal(expectedStatus, status);
    }

    [Theory]
    [InlineData(SmartDiningSystem.Application.DTOs.TableAccess.TableAccessScanResultType.Success, 200)]
    [InlineData(SmartDiningSystem.Application.DTOs.TableAccess.TableAccessScanResultType.InvalidRequest, 400)]
    [InlineData(SmartDiningSystem.Application.DTOs.TableAccess.TableAccessScanResultType.Unauthorized, 401)]
    [InlineData(SmartDiningSystem.Application.DTOs.TableAccess.TableAccessScanResultType.NotFound, 404)]
    [InlineData(SmartDiningSystem.Application.DTOs.TableAccess.TableAccessScanResultType.Occupied, 409)]
    [InlineData(SmartDiningSystem.Application.DTOs.TableAccess.TableAccessScanResultType.Reserved, 409)]
    [InlineData(SmartDiningSystem.Application.DTOs.TableAccess.TableAccessScanResultType.Blocked, 409)]
    public void TableAccessScanStatusCode_ReflectsDecisionState(
        SmartDiningSystem.Application.DTOs.TableAccess.TableAccessScanResultType resultType,
        int expectedStatusCode)
    {
        var resolver = typeof(SmartDiningSystem.Api.Controllers.TableAccessController)
            .GetMethod("ResolveStatusCode", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);

        Assert.NotNull(resolver);

        var decision = new SmartDiningSystem.Application.DTOs.TableAccess.TableAccessScanResponseDto
        {
            ResultType = resultType
        };

        var statusCode = resolver.Invoke(null, [decision]);

        Assert.Equal(expectedStatusCode, statusCode);
    }
}
