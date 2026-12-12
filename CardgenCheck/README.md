# CardgenCheck（AutoAnthony API 编译校验）

这个目录**不是示例，也不是可玩的 mod**。它唯一的职责：把 `CardTinkeringApi` / 组件注册那一套 API 对着**真的 `AutoAnthony.dll`** 编译一遍，编译期锁死文档里的每个签名、每个参数名、每个重载。

## 为什么要单独一个项目

`Sts2ModExamples` 的产物契约是「**纯原生**，只引用 `sts2.dll` + `0Harmony.dll`」——这写在仓库 README 第一行。cardgen 那批 API 全在第三方工坊 mod AutoAnthony 里，一旦编进主项目：

- 主 DLL 的 AssemblyRef 里会多出一条 `AutoAnthony`，**没装那个 mod 的玩家加载 mod 时直接 TypeLoadException**；
- 「零第三方运行时依赖」就成了空话。

所以本目录有独立的 `CardgenCheck.csproj`：**不引用主项目、不被主项目引用**，主 csproj 里用 `<Compile Remove="CardgenCheck/**/*.cs" />` 把它挡在编译之外，产物也从不 `CopyToModsFolder`。

| | Sts2ModExamples | CardgenCheck |
|---|---|---|
| 产出可玩 mod | ✅ | ❌（只校验，不部署） |
| 引用 AutoAnthony | ❌ 永远不会 | ✅ 仅在装了时 |
| 参与 CI | ✅ | ❌（CI 拿不到 AutoAnthony） |

## 用

```powershell
dotnet build CardgenCheck/CardgenCheck.csproj -v m
```

会从 Steam 注册表推工坊目录（`<Steam 库根>/workshop/content/2868840/3786611028`），也可显式指定：

```powershell
dotnet build CardgenCheck/CardgenCheck.csproj -v m -p:AutoAnthonyDir="E:/SteamLibrary/steamapps/workshop/content/2868840/3786611028"
```

**先看构建日志这两行之一**，它才是「这次到底验没验」的判据：

- `[cardgen-check] 已找到 AutoAnthony.dll（…）→ 真编译校验参与构建`
- `[cardgen-check] 未找到 AutoAnthony.dll → 跳过（未装工坊 mod；这不等于验证通过）`

跳过时构建仍然成功——但那是「没验」，不是「验过」。

## 文件

| 文件 | 覆盖的 API 面 |
|---|---|
| `CardgenTinkeringFlow.cs` | `CardTinkeringApi` v6 全流程（原型→改槽→校验→重建→序列化往返→预算分析→关键词原型）+ `AutoAnthonyEditorApi` v2 身份重掷 |
| `CardgenPackageRegistration.cs` | `ComponentApi`/`ComponentPackageApi` v3、`ComponentRuntimeApi` v1、`ComponentPresentationApi` v2、`ComponentKeywordRuntimeApi` v1、`ExternalComponentCharacterApi` v4、`NativeCardDecompositionApi` v1、`AutoAnthonyNativeCardApi` v3、`AutoAnthonyFreeformCardApi` v2、`AutoAnthonySettingsApi` v5、`AutoAnthonyBalanceAdjustmentApi` v1 |

## 这两个文件证明什么、不证明什么

**证明**：文档里写的类名、方法名、参数类型、具名实参的大小写、重载选择、返回值用法，都和 0.3.165 那个真 DLL 对得上。写错就是 `CS0246`/`CS1739`/`CS1503`。

**不证明**：运行时行为。这套注册/编辑流程在游戏里能不能跑通，得进游戏实测——编译通过只说明签名没写错。

## 运行时的用法（存档备查）

`CardgenTinkeringFlow.Run(seed)` 返回一份可读报告，不需要战斗上下文。注册那一套**必须**在首次 profile/卡查询之前完成，且首用即冻结：`CardgenPackageRegistration.RegisterAll()` 只该在自己的初始化阶段调一次。

这两条是给**真正要用 AutoAnthony API 的人**看的——本项目自己从不调用它们。