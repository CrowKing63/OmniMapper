param(
    [Parameter(Mandatory = $true)]
    [string] $Path
)

$text = [System.IO.File]::ReadAllText($Path)
$bytes = [byte[]]($text -split '\s+' | Where-Object { $_ } | ForEach-Object { [Convert]::ToByte($_, 16) })

if ($bytes.Length -ne 32) {
    throw "Expected 32 bytes, got $($bytes.Length)."
}

[pscustomobject]@{
    Magic       = ('0x{0:X4}' -f [BitConverter]::ToUInt16($bytes, 0))
    Version     = $bytes[2]
    MessageType = $bytes[3]
    DeviceId    = [BitConverter]::ToUInt32($bytes, 4)
    Sequence    = [BitConverter]::ToUInt32($bytes, 8)
    TimestampMs = [BitConverter]::ToUInt32($bytes, 12)
    InputKind   = $bytes[16]
    Flags       = $bytes[17]
    AxisX       = [BitConverter]::ToInt16($bytes, 20)
    AxisY       = [BitConverter]::ToInt16($bytes, 22)
    AxisZ       = [BitConverter]::ToInt16($bytes, 24)
    AxisRz      = [BitConverter]::ToInt16($bytes, 26)
    Buttons     = ('0x{0:X8}' -f [BitConverter]::ToUInt32($bytes, 28))
}
