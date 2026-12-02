/* SPDX-License-Identifier: GPL-3.0-only */
#include <stdint.h>
#include <stdlib.h>
#include "pal_core.h"

/* PAL-CRT has shared filter state. The managed host serializes calls. */
__declspec(dllexport) int
tapetube_pal_process_v1(const unsigned char *input, unsigned char *output,
                       size_t length, int width, int height, unsigned frame,
                       int phase_error, int delay_line, int noise)
{
    struct PAL_CRT *crt;
    struct PAL_SETTINGS settings = {0};
    if (!input || !output || width < 1 || height < 1 || width > 16384 || height > 16384 ||
        (size_t)width * height > 24000000 || length != (size_t)width * height * 4 ||
        phase_error < 0 || phase_error > 2 || delay_line < 0 || delay_line > 1 ||
        noise < 0 || noise > 24)
        return 1;

    crt = malloc(sizeof *crt);
    if (!crt) return 2;
    pal_init(crt, width, height, PAL_PIX_FORMAT_BGRA, output);
    crt->chroma_correction = delay_line;
    settings.data = input;
    settings.format = PAL_PIX_FORMAT_BGRA;
    settings.w = width;
    settings.h = height;
    settings.as_color = 1;
    /* Render a progressive image with a repeatable PAL subcarrier phase. */
    settings.field = (frame & 3u) * 2u;
    settings.color_phase_error = phase_error;
    settings.yoffset = 8;
    pal_modulate(crt, &settings);
    pal_demodulate(crt, noise);
    free(crt);
    for (size_t i = 3; i < length; i += 4)
        output[i] = input[i];
    return 0;
}
