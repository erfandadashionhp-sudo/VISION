using System.Collections.ObjectModel;
using VISION.Domain.Enums;

namespace VISION.Domain.ValueObjects;

public sealed record RegisterMappingDefinition
{
    private readonly ReadOnlyCollection<RegisterEnumValueMapping> _enumerationValueMappings;

    public const string ModbusTcpProtocol = "Modbus TCP";
    public const string ModbusRtuProtocol = "Modbus RTU";

    public string Protocol { get; }
    public string Address { get; }
    public int? FunctionCode { get; }
    public int? RegisterCount { get; }
    public RegisterRawDataType RawDataType { get; }
    public bool? IsSigned { get; }
    public RegisterByteOrder? ByteOrder { get; }
    public RegisterWordOrder? WordOrder { get; }
    public decimal? Scale { get; }
    public decimal? Offset { get; }
    public IReadOnlyCollection<RegisterEnumValueMapping> EnumerationValueMappings => _enumerationValueMappings;
    public bool IsProtocolSupported =>
        Protocol is ModbusTcpProtocol or ModbusRtuProtocol;

    public RegisterMappingDefinition(
        string protocol,
        string address,
        RegisterRawDataType rawDataType,
        int? functionCode = null,
        int? registerCount = null,
        bool? isSigned = null,
        RegisterByteOrder? byteOrder = null,
        RegisterWordOrder? wordOrder = null,
        decimal? scale = null,
        decimal? offset = null,
        IEnumerable<RegisterEnumValueMapping>? enumerationValueMappings = null)
    {
        Protocol = RequireIdentity(protocol, nameof(protocol));
        Address = RequireValue(address, nameof(address));

        if (!Enum.IsDefined(typeof(RegisterRawDataType), rawDataType))
        {
            throw new ArgumentOutOfRangeException(nameof(rawDataType));
        }

        if (functionCode is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(functionCode), "Function code must be positive when supplied.");
        }

        if (IsModbusProtocol(Protocol) && functionCode is > byte.MaxValue)
        {
            throw new ArgumentOutOfRangeException(nameof(functionCode), "Modbus function code must fit in one byte.");
        }

        if (registerCount is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(registerCount), "Register count must be positive when supplied.");
        }

        if (IsModbusProtocol(Protocol) && (!functionCode.HasValue || !registerCount.HasValue))
        {
            throw new ArgumentException("Modbus mappings require a function code and register count.");
        }

        if (isSigned.HasValue && rawDataType is not (RegisterRawDataType.Integer or RegisterRawDataType.Decimal))
        {
            throw new ArgumentException("Signedness only applies to numeric raw data.", nameof(isSigned));
        }

        if (byteOrder.HasValue && !Enum.IsDefined(typeof(RegisterByteOrder), byteOrder.Value))
        {
            throw new ArgumentOutOfRangeException(nameof(byteOrder));
        }

        if (wordOrder.HasValue && !Enum.IsDefined(typeof(RegisterWordOrder), wordOrder.Value))
        {
            throw new ArgumentOutOfRangeException(nameof(wordOrder));
        }

        if ((byteOrder.HasValue || wordOrder.HasValue)
            && rawDataType is not (RegisterRawDataType.Integer or RegisterRawDataType.Decimal or RegisterRawDataType.Bytes))
        {
            throw new ArgumentException("Byte and word ordering do not apply to this raw data type.", nameof(byteOrder));
        }

        if ((scale.HasValue || offset.HasValue)
            && rawDataType is not (RegisterRawDataType.Integer or RegisterRawDataType.Decimal))
        {
            throw new ArgumentException("Scaling and offset only apply to numeric raw data.", nameof(scale));
        }

        if (scale == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(scale), "Scale cannot be zero.");
        }

        var enumMappings = (enumerationValueMappings ?? []).ToArray();
        if (enumMappings.Any(mapping => mapping is null))
        {
            throw new ArgumentException("Enumeration mappings cannot contain null entries.", nameof(enumerationValueMappings));
        }

        if (rawDataType == RegisterRawDataType.Enumeration && enumMappings.Length == 0)
        {
            throw new ArgumentException(
                "Enumeration raw data requires an explicit mapping to semantic parameter options.",
                nameof(enumerationValueMappings));
        }

        if (rawDataType != RegisterRawDataType.Enumeration && enumMappings.Length > 0)
        {
            throw new ArgumentException(
                "Raw enumeration values can only be supplied for enumeration data.",
                nameof(enumerationValueMappings));
        }

        if (enumMappings.Select(mapping => mapping.RawValue).Distinct(StringComparer.Ordinal).Count() != enumMappings.Length)
        {
            throw new ArgumentException("Raw enumeration values must be unique.", nameof(enumerationValueMappings));
        }

        FunctionCode = functionCode;
        RegisterCount = registerCount;
        RawDataType = rawDataType;
        IsSigned = isSigned;
        ByteOrder = byteOrder;
        WordOrder = wordOrder;
        Scale = scale;
        Offset = offset;
        _enumerationValueMappings = Array.AsReadOnly(enumMappings);
    }

    private static string RequireValue(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        return value.Trim();
    }

    private static string RequireIdentity(string value, string parameterName)
    {
        var identity = RequireValue(value, parameterName);
        if (identity.Any(char.IsControl))
        {
            throw new ArgumentException("Protocol identifiers cannot contain control characters.", parameterName);
        }

        return identity;
    }

    private static bool IsModbusProtocol(string protocol)
    {
        return protocol is ModbusTcpProtocol or ModbusRtuProtocol;
    }
}
