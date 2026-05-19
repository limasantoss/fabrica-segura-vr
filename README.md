# Fábrica Segura VR

## Identificacao

- Aluno: Igor Lima
- Trilha: Web 3 Metaverso/XR
- Projeto: Fábrica Segura VR
- Nome tecnico: FabricaSeguraVR

## Apresentacao

Fabrica Segura VR e uma simulacao desenvolvida em Unity para treinamento de seguranca em uma Smart Factory. O projeto apresenta um ambiente industrial virtual com foco em observacao, navegacao e interacao com um ponto critico de seguranca operacional.

## Objetivo

O objetivo e permitir que o usuario caminhe por uma sala industrial, observe uma linha de producao e interaja com um botao de emergencia, entendendo de forma pratica a resposta visual do sistema a um evento de parada.

## Contexto de Metaverso

A proposta representa um treinamento remoto e imersivo em ambiente virtual profissional. Dentro da trilha de metaverso/XR, o projeto demonstra como um espaco industrial pode ser recriado digitalmente para estudo, simulacao de procedimentos e familiarizacao com protocolos de seguranca.

## Tecnologias

- Unity 6000.3.13f1 LTS
- Universal 3D / URP
- C#
- XR Plugin Management
- OpenXR
- Android / Meta Quest
- Git e Gitflow

## Requisitos Atendidos

- Projeto Unity compativel com Meta XR/OpenXR
- Build preparado para Android/Meta Quest
- XR Plugin Management configurado
- Movimentacao no PC/Editor
- Chao navegavel
- Ambiente tematico industrial
- Pelo menos 5 objetos 3D
- Pelo menos 1 interacao funcional em C#
- Hierarquia organizada
- Documentacao README e relatorio tecnico

## Como Abrir

1. Abra o projeto pelo Unity Hub.
2. Use a versao Unity 6000.3.13f1 LTS.
3. Abra a cena principal em `Assets/FabricaSeguraVR/Scenes/FabricaSegura_Main.unity`.

## Controles

- `W/A/S/D`: movimentar
- `Mouse`: olhar
- `Shift`: correr
- `Esc`: liberar cursor
- `Clique esquerdo`: travar cursor
- `E`: interagir com o botao de emergencia

## Interacao Principal

O fluxo principal da experiencia acontece no botao de emergencia. Ao se aproximar do equipamento, o usuario recebe uma instrucao visual. Ao pressionar `E`, o sistema alterna entre o estado normal e o estado de emergencia, atualizando mensagens e materiais visuais da fabrica. Ao pressionar `E` novamente, a linha retorna ao estado normal.

## Estrutura de Pastas

```text
Assets/FabricaSeguraVR/
├── Scenes/
├── Scripts/
├── Materials/
└── Docs/
```

## Principais Elementos da Cena

- `Chao_Industrial`
- `Parede_Fundo`
- `Parede_Esquerda`
- `Parede_Direita`
- `Esteira_Producao`
- `Maquina_Principal`
- `Caixas_Produto`
- `Botao_Emergencia`
- `Painel_Controle`
- `Luz_Status`
- `Texto_Instrucao`
- `Placas_Seguranca`

## Processo de Desenvolvimento

O desenvolvimento passou por configuracao inicial do projeto Unity, criacao da cena industrial, implementacao da movimentacao para PC/Editor, criacao da interacao do botao de emergencia, configuracao para Android/XR, polimento visual manual da cena e consolidacao da documentacao final.

## Status

O projeto esta em fase final de documentacao e preparacao de release, com a base tecnica organizada para entrega, publicacao do repositorio e abertura da branch de versao.
