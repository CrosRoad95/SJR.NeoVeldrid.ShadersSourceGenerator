#version 450

#extension GL_KHR_vulkan_glsl : enable

layout(location = 0) in vec2 inPosition;
layout(location = 1) in vec4 inColor;
layout(location = 0) out vec4 outColor;

// ============================================================
// Scalar uniforms
// ============================================================

layout(set = 0, binding = 0) uniform ScalarUniformBlock
{
    float scalarValue;
} scalarUniform;


// ============================================================
// Vector uniforms
// ============================================================

layout(set = 0, binding = 1) uniform VectorUniformBlock
{
    vec2 vector2Value;
    vec3 vector3Value;
    vec4 vector4Value;
} vectorUniform;


// ============================================================
// Matrix uniforms
// ============================================================

layout(set = 0, binding = 2) uniform MatrixUniformBlock
{
    mat2 matrix2Value;
    mat3 matrix3Value;
    mat4 matrix4Value;
} matrixUniform;


// ============================================================
// Arrays
// ============================================================

layout(set = 0, binding = 3) uniform ArrayUniformBlock
{
    float floatArray[4];
    vec4 vectorArray[8];
} arrayUniform;


// ============================================================
// Simple struct
// ============================================================

struct SimpleValueStruct
{
    float simpleValue;
};

layout(set = 1, binding = 0) uniform SimpleStructUniformBlock
{
    SimpleValueStruct simpleStruct;
} simpleStructUniform;

layout(set = 1, binding = 1) uniform SimpleStructWithValueUniform
{
    SimpleValueStruct simpleStruct;
    float value;
} simpleStructWithValueUniform;


// ============================================================
// Mixed struct
// ============================================================

struct MixedValueStruct
{
    float mixedFloat;
    vec2 mixedVector;
    vec4 mixedColor;
    mat4 mixedMatrix;
};

layout(set = 1, binding = 2) uniform MixedStructUniformBlock
{
    MixedValueStruct mixedStruct;
} mixedStructUniform;


// ============================================================
// Nested structs
// ============================================================

struct NestedInnerStruct
{
    float nestedInnerValue;
};

struct NestedOuterStruct
{
    NestedInnerStruct nestedInner;
};

layout(set = 1, binding = 3) uniform NestedStructUniformBlock
{
    NestedOuterStruct nestedStruct;
} nestedStructUniform;


// ============================================================
// Struct arrays
// ============================================================

struct ArrayElementStruct
{
    float elementValue;
};

layout(set = 1, binding = 4) uniform StructArrayUniformBlock
{
    ArrayElementStruct elements[16];
} structArrayUniform;


// ============================================================
// Struct containing arrays
// ============================================================

struct ArrayContainerStruct
{
    float values[8];
};

layout(set = 1, binding = 5) uniform StructArrayMemberUniformBlock
{
    ArrayContainerStruct arrayContainer;
} structArrayMemberUniform;


// ============================================================
// Deep nesting
// ============================================================

struct DeepLevelThreeStruct
{
    float deepValue;
};

struct DeepLevelTwoStruct
{
    DeepLevelThreeStruct deepChild;
};

struct DeepLevelOneStruct
{
    DeepLevelTwoStruct deepChild;
};

layout(set = 2, binding = 0) uniform DeepNestedUniformBlock
{
    DeepLevelOneStruct deepRoot;
} deepNestedUniform;

// ============================================================
// Multiple descriptor sets
// ============================================================

layout(set = 3, binding = 0) uniform DescriptorSetThreeUniformBlock
{
    float setThreeValue;
} descriptorSetThreeUniform;


layout(set = 4, binding = 0) uniform DescriptorSetFourUniformBlock
{
    float setFourValue;
} descriptorSetFourUniform;

// ============================================================
// Resources
// ============================================================

layout(set = 5, binding = 0) buffer DescriptorSetFiveBuffer
{
    uint data[];
} descriptorSetFiveBuffer;

layout(set = 5, binding = 1) uniform sampler2D descriptorSetFiveTexture;

layout(set = 5, binding = 2) uniform sampler descriptorSetFiveSampler;

layout(set = 5, binding = 3) uniform texture2D descriptorSetFiveImage;

void main()
{
    gl_Position = vec4(inPosition, 0, 1);
    outColor = inColor;
}