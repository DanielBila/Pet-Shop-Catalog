# 🐾 Pet Shop Catalog (C#)

Aplicação de console em **C# / .NET 10** para cadastrar os animais de um pet shop (cães e gatos): listar, adicionar e remover, por meio de um menu interativo.

> Existe também uma versão em Java, com interface gráfica Swing: [AdoptPetCatalog_Java](https://github.com/DanielBila/AdoptPetCatalog_Java).

## ✨ Funcionalidades

- Menu interativo no console
- Cadastro de **cães** e **gatos** com nome, idade, sexo e raça (a data de cadastro é registrada automaticamente)
- Listagem de todos os animais cadastrados
- Remoção de um animal escolhido pelo número na lista
- Validação das entradas: uma opção inválida mostra uma mensagem e volta ao menu

```
TotalList - 1
Add Animal - 2
Remove Animal - 3
Exit - 9

Type   Name  Age Sex Race
Dog - Thor, 3, M, Labrador
Cat - Mia, 1, F, Siamês
```

## 🚀 Como executar

Pré-requisito: [.NET SDK 10](https://dotnet.microsoft.com/download)

```bash
git clone https://github.com/DanielBila/Pet-Shop-Catalog.git
cd Pet-Shop-Catalog
dotnet run --project PetShopCatalog
```

Ou abra o `PetShopCatalog.slnx` no Visual Studio e pressione **F5**.

## 🏗️ Estrutura

```
PetShopCatalog/
├── Entities/
│   ├── IAnimal.cs     # Interface comum a todos os animais
│   ├── Dog.cs         # Cão
│   └── Cat.cs         # Gato
├── Service/
│   └── Connection.cs  # Operações do menu: listar, adicionar e remover
└── Program.cs         # Loop do menu principal
```

## 🧠 Conceitos aplicados

- **Interfaces** e **polimorfismo** (`List<IAnimal>` guarda cães e gatos juntos)
- Métodos genéricos (`ListPrint<T>`)
- Expressões `switch` para escolher o tipo de animal
- Tratamento de exceções para entradas inválidas

## 🛠️ Tecnologias

- C#
- .NET 10
- Aplicação de console

## 👤 Autor

**Daniel Bila** — [GitHub](https://github.com/DanielBila)
