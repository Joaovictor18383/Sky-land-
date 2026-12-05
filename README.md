<div align="center">

<img src="Assets/emblem.png" alt="SKY LAND" width="104" />

# SKY LAND

**Sua central de controle para executores e ferramentas do Roblox.**

<sub>Uma interface organizada, downloads centralizados e atualizações em um só lugar.</sub>

<br />

[![Windows](https://img.shields.io/badge/Windows-x64-8B17C0?style=for-the-badge&logo=windows&logoColor=white)](https://www.microsoft.com/windows)
[![.NET](https://img.shields.io/badge/.NET-8.0-8B17C0?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Repositório](https://img.shields.io/badge/GitHub-SKY%20LAND-8B17C0?style=for-the-badge&logo=github&logoColor=white)](https://github.com/Joaovictor18383/Sky-land-)

</div>

---

## ✦ Sobre o projeto

O **SKY LAND** reúne executores e ferramentas em um aplicativo para Windows. A proposta é facilitar downloads, atualizações e tarefas de manutenção por meio de uma interface simples e centralizada.

## 🎮 Executores

| Executor | Recursos |
|:--|:--|
| ⚡ **Potassium** | Download com verificação de dependências. |
| 🔮 **Madium** | Download, atualização e reparação. |
| 🔴 **Real** | Download do instalador e dependências necessárias. |

## 🧰 Ferramentas

| Ferramenta | Recursos |
|:--|:--|
| 📊 **Status WEAO** | Consulta do status dos executores. |
| 🖥️ **AnyDesk** | Download da ferramenta de acesso remoto. |
| 🐟 **Fishstrap** | Download da versão mais recente via GitHub API. |
| 👤 **Roblox Account Manager** | Gerenciamento de contas Roblox. |
| 🌐 **MultiBloxy** | Ferramenta para trabalhar com múltiplas instâncias. |

## ⚙️ Recursos do aplicativo

- 📁 Escolha da pasta padrão para downloads.
- 🔄 Verificação de novas versões pelo GitHub.
- 📜 Histórico de versões publicadas.
- 🧹 Limpeza de arquivos temporários.
- 🎨 Interface escura com a identidade visual roxa do SKY LAND.

<div align="center">

**Cor principal da interface**

<img src="https://img.shields.io/badge/%238B17C0-%238B17C0?style=for-the-badge" alt="Roxo SKY LAND #8B17C0" />

</div>

## 💻 Requisitos

- Windows 10/11 de 64 bits.
- .NET 8.0 Desktop Runtime.
- Microsoft Edge WebView2.
- Microsoft Visual C++ Redistributable (x64 e x86).

> Na primeira inicialização, o SKY LAND verifica as dependências necessárias e oferece a instalação quando algum componente estiver ausente.

## 🚀 Como começar

### Usando o executável

1. Acesse a área de [Releases](https://github.com/Joaovictor18383/Sky-land-/releases).
2. Baixe o executável **SKY LAND** disponibilizado na versão desejada.
3. Abra o arquivo e siga as instruções apresentadas pelo aplicativo.

### Compilando o código-fonte

Clone o repositório:

```bash
git clone https://github.com/Joaovictor18383/Sky-land-.git
```

Abra o arquivo `SkyLand.csproj` no Visual Studio 2022 ou use o terminal para publicar:

```bash
dotnet publish -c Release -r win-x64
```

## 🔄 Atualizações

O aplicativo pode consultar o repositório oficial para verificar se existe uma versão mais recente. O histórico de versões também fica disponível nas configurações.

## 👨‍💻 Créditos

**Desenvolvido por:** Joaovictor36484

**Repositório oficial:** [Joaovictor18383/Sky-land-](https://github.com/Joaovictor18383/Sky-land-)

---

<div align="center">

**SKY LAND** · Feito com 💜

<sub>Projeto para Windows · Tema roxo #8B17C0</sub>

</div>


## Pacote leve para distribuição

Execute `.\Build-Release.ps1` no Windows com o SDK do .NET 8 instalado. O pacote final fica em `release-v<VERSAO>\SKY LAND.exe`. Distribua esse arquivo: ele usa o .NET Framework já presente no Windows para verificar o .NET 8 e perguntar antes de baixar o instalador oficial, caso necessário. As demais dependências também exigem confirmação. A pasta `payload` contém o aplicativo interno e não deve ser distribuída separadamente.
