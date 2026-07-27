#version 450

#extension GL_KHR_vulkan_glsl : enable

#include "shared.glsl"

layout(location = 0) in vec2 inPosition;
layout(location = 1) in vec4 inColor;
layout(location = 0) out vec4 outColor;

void main()
{
    gl_Position = vec4(inPosition, 0, 1);
    outColor = inColor;
}