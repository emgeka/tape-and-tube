// SPDX-License-Identifier: GPL-3.0-only
namespace Ntscrt.Windows;

internal static class FilmNoise
{
    internal static uint Hash(uint value)
    {
        value = unchecked((value ^ (value >> 16)) * 0x7feb352dU);
        value = unchecked((value ^ (value >> 15)) * 0x846ca68bU);
        return value ^ (value >> 16);
    }
}
