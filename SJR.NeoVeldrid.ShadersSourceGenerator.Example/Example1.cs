namespace SJR.NeoVeldrid.ShadersSourceGenerator.Example;

[SJRNeoVeldridShadersSourceGenerator.Location("Assets/Shaders/Compiled/")]
[SJRNeoVeldridShadersSourceGenerator.ShaderInputNamePattern("{{file_name}}Vertex")]
[SJRNeoVeldridShadersSourceGenerator.StructNamePattern("{{file_name}}{{type_name}}")]
public partial class MyShaders;