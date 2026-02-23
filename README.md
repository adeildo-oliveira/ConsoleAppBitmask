# 🛡️ Bitmask: Data Pre-selection Strategy

Este repositório demonstra a implementação e os benefícios de utilizar **Bitmasks** (Máscaras de Bits) como uma estratégia de performance para pré-seleção e filtragem de dados em C#.

## 🚀 O Conceito

A estratégia de Bitmask consiste em mapear atributos, estados ou categorias de um objeto para bits individuais dentro de um único valor numérico (geralmente um `int`, `uint` ou `long`). Isso permite que múltiplos critérios sejam avaliados simultaneamente em um único ciclo de instrução da CPU.

### Por que utilizar para Pré-Seleção?

1.  **Performance Atômica**: Operações bitwise (`&`, `|`, `~`) são as mais rápidas que um processador pode executar.
2.  **Economia de Memória**: É possível armazenar até 64 estados booleanos em um único campo de 8 bytes (`long`).
3.  **Filtragem de Baixo Nível**: Ideal para descartar rapidamente grandes volumes de dados irrelevantes antes que eles atinjam a lógica de negócio complexa ou serializações pesadas.

---

## 🛠️ Implementação em C#

Utilizamos o atributo `[Flags]` no `enum` para garantir legibilidade e suporte nativo no .NET para operações de conjunto.

```csharp
[Flags]
public enum ProductAttributes : uint
{
    None = 0,
    CorrelationId = 1,  // 0001
    Email = 2,          // 0010
    Telefone = 4,       // 0100
    CpfCnpj = 8         // 1000
}
