// SPDX-License-Identifier: GPL-3.0-only
namespace Ntscrt.Windows;

internal sealed record CrtDisplayProfile(string Id, string TitleResource, string DescriptionResource, string Shader,
    IReadOnlyDictionary<string, float> Parameters)
{
    public static IReadOnlyList<CrtDisplayProfile> Profiles { get; } =
    [
        new("living-room-crt", "CrtLivingRoomName", "CrtLivingRoomDescription", "crt-royale",
            new Dictionary<string, float>
            {
                ["geom_mode_runtime"] = 2,
                ["geom_radius"] = 2.2f,
                ["mask_triad_size_desired"] = 4,
                ["beam_horiz_filter"] = 1,
                ["beam_horiz_sigma"] = 0.45f,
                ["halation_weight"] = 0.04f,
                ["diffusion_weight"] = 0.10f
            }),
        new("studio-crt", "CrtStudioName", "CrtStudioDescription", "crt-aperture",
            new Dictionary<string, float>
            {
                ["SHARPNESS_IMAGE"] = 3,
                ["SHARPNESS_EDGES"] = 4,
                ["GLOW_HALATION"] = 0.03f,
                ["GLOW_DIFFUSION"] = 0.02f,
                ["MASK_SIZE"] = 1,
                ["MASK_STRENGTH"] = 0.20f
            })
    ];

    public bool Matches(string? shader, IReadOnlyDictionary<string, float> values) =>
        shader == Shader && Parameters.Count == values.Count &&
        Parameters.All(pair => values.TryGetValue(pair.Key, out var value) && value == pair.Value);
}
