# 🧠 Projeto: Downloader – Revisão e Correção de Código

## 📋 Visão Geral
Este projeto faz parte de uma **avaliação técnica para Desenvolvedor Sênior (C#)**, com foco em análise de código, identificação de problemas e aplicação de boas práticas de programação assíncrona e concorrente.

O código original apresentava diversos problemas relacionados a **concorrência**, **gestão de recursos**, **uso incorreto de async/await** e **boas práticas de codificação**.  
A versão corrigida garante **segurança de threads**, **uso eficiente de recursos** e **tratamento adequado de exceções**.

---

## ⚠️ Problemas Identificados

| Problema | Descrição | Impacto Real |
|-----------|------------|--------------|
| ❌ Falta de `await` nas chamadas de `DownloadAsync` | As tarefas de download eram iniciadas, mas não aguardadas. | O método `Main` terminava antes dos downloads concluírem, resultando em `Cache size = 0`. |
| ❌ Uso inseguro de `List<string>` | A lista era compartilhada entre tarefas sem controle de concorrência. | Corrupção de memória, exceções de execução e perda de dados. |
| ❌ Criação de um novo `HttpClient` a cada chamada | Cada requisição criava uma nova instância de `HttpClient`. | Causa **exaustão de soquetes** e degrada o desempenho. |
| ❌ Falta de tratamento de exceções em tarefas assíncronas | Falhas durante os downloads não eram capturadas. | Erros silenciosos e difícil depuração. |
| ❌ Mensagens de log fora de ordem | Logs eram exibidos antes do término das tarefas. | Saída incorreta e confusa para o usuário. |

---

## ✅ Correções Implementadas

- Utilização de uma **instância única e estática de `HttpClient`** (boa prática recomendada pela Microsoft).  
- Substituição de `List<string>` por **`ConcurrentBag<string>`**, que é **thread-safe**.  
- Uso de `await Task.WhenAll(...)` para **aguardar todas as tarefas finalizarem** antes de exibir o resultado.  
- Adição de **tratamento de exceções (`try/catch`)** no método assíncrono `DownloadAsync`.  
- Melhoria da **legibilidade e clareza dos logs**.

---

## 💻 Código Corrigido e Executável

(ver arquivo `Downloader.cs` neste projeto)

---

## ▶️ Como Executar o Projeto

1. Clone o repositório:
   ```bash
   git clone https://github.com/seuusuario/downloader-csharp.git
   cd downloader-csharp
   ```

2. Compile e execute:
   ```bash
   dotnet build
   dotnet run
   ```

3. Saída esperada:
   ```
   Iniciando downloads...
   Downloads concluídos! Itens no cache: 10
   ```

---

## 🧠 Aprendizados

- Sempre utilize `await` para aguardar operações assíncronas que impactam no resultado.  
- Prefira coleções **thread-safe** quando houver acesso concorrente.  
- Reutilize o `HttpClient` para evitar problemas de desempenho e recursos.  
- Sempre trate exceções em tarefas assíncronas — falhas silenciosas são perigosas.  
- Use `Task.WhenAll` para coordenar múltiplas tarefas simultâneas de forma previsível.

---

## 🏁 Conclusão

A versão revisada segue boas práticas de:
- **Programação assíncrona em C#**
- **Gerenciamento eficiente de recursos**
- **Segurança de threads**
- **Tratamento robusto de exceções**

O resultado é um código **mais seguro, previsível e performático** — pronto para uso em um ambiente de produção.
