using Browser;
using Browser.BrowserUI;
using GraphicsCore.Events;
using GraphicsCore.Shaders;
using InstanceFinderCore;
using Vulkan;
using Renderer;
using Silk.NET.Vulkan.Extensions.KHR;
using TextCore;
using PrimitiveCore.Shader;
using PrimitiveCore.Model;
using TextCore.Text;
using VulkanManager;
using VulkanManager.BufferManager;
using AutoLoad;

bool ok = RenderDocIntegration.RenderDocApi.Init();
Console.WriteLine($"RenderDoc API available: {ok}");

SdlManager.SdlManager.Init();

RenderEngine renderEngine = new([KhrSwapchain.ExtensionName]);


unsafe
{
    renderEngine.Init(SdlManager.SdlManager.GetInstanceExtensions(out uint count), count);
}

Console.WriteLine("Set up vulkan");
BrowserWindow browserWindow = new();
browserWindow.Create("", 800, 800, SDL.SDL_WindowFlags.SDL_WINDOW_MOUSE_CAPTURE | SDL.SDL_WindowFlags.SDL_WINDOW_RESIZABLE);
browserWindow.CreateSurfaceAndSwapchain();
Console.WriteLine("Picking the best device");
Console.WriteLine("Browser window surface " + browserWindow.surface);
renderEngine.PickDevice(browserWindow.KhrSurface, browserWindow.surface);
browserWindow.SetupVulkan();
Depth.FindDepthFormat();

Console.WriteLine("Creating instances");
InstancesBootstrap.CreateInstances();
Console.WriteLine("Created instances");

InstanceRegistry.InitInstances();
InstanceRegistry.Get<FontsManager>().LoadFont("google-noto/NotoSerif-Regular.ttf");


#region Shaders loading
ShaderCreator<NodeShader> nodeShaderCreator = new();

var defaultNodeShader = nodeShaderCreator.CreateShader<MeshData<ushort>, ModelGPUData>("PrimitiveCore/uiShader");
NodeCreator.SetDefaultShader(defaultNodeShader);

var defaultTextShader = TextShader.Create<TextLineGPUData>("TextCore/textShader");

renderEngine.RegisterShaders(defaultNodeShader, defaultTextShader);
// fontManager.LoadFont("stix-fonts/STIXTwoText-Regular.otf");
// fontManager.LoadFont("sil-padauk-fonts/Padauk-Regular.ttf");
#endregion

var _transferCommandPoolManager = InstanceRegistry.Get<TransferCommandPoolManager>();

_transferCommandPoolManager.RegisterTransferManagers(InstanceRegistry.Get<RingBufferManager>());
_transferCommandPoolManager.RegisterTransferManagers(InstanceRegistry.Get<PrimitiveModelsDb>());

SiteRenderer mainBrowser = new(new LoginSite());
browserWindow.SetTextureRenderer(mainBrowser);
browserWindow.Start();

SdlManager.SdlManager.Run();

// browserWindow.SetTextureRenderer(mainBrowser);
// browserWindow.Run();


// InstanceRegistry.Dispose();


// SvgLoader.Loader.Parse(_document);

// SvgLoader.Loader.Parse(@"
// <svg  viewBox=""0 0 640 640"" html>
//     <!--!Font Awesome Free v7.2.0 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free Copyright 2026 Fonticons, Inc.-->
//     <path d=""M39 39C48.4 29.6 63.6 29.6 72.9 39L601 567C610.4 576.4 610.4 591.6 601 600.9C591.6 610.2 576.4 610.3 567.1 600.9L39 73C29.7 63.6 29.7 48.4 39 39z"" a/>
// </svg>");

