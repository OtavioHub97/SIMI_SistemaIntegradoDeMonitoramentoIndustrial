# Sistema Integrado de Monitoramento Industrial (SIMI)

## Sobre o Projeto
O Sistema Integrado de Monitoramento Industrial (SIMI) foi desenvolvido como solução para a Situação de Aprendizagem (SA), com foco em persistência de dados, comunicação entre sistemas distribuídos e documentação de APIs industriais.

A aplicação implementa uma arquitetura completa para coleta, validação, armazenamento e visualização de sinais industriais críticos, simulando um ambiente real de monitoramento em tempo quase real.

---

## Identificação Acadêmica

- Aluno: Otavio Henrique Barbosa Soares  
- Instituição: SENAI Afonso Greco  
- Disciplina: Desenvolvimento de Sistemas  
- Professor: Frederico Martins Aguiar  

---

## Tecnologias Utilizadas

- Linguagem: C# com .NET 8.0  
- Arquitetura: API RESTful  
- Persistência de Dados: Entity Framework Core com SQLite  
- Interface Desktop: WPF (Windows Presentation Foundation) com padrão MVVM  
- Documentação da API: Swagger (OpenAPI 3.0)  
- Controle de Versão: Git / GitHub  

---

## Estrutura da Solução

A solução foi modularizada para garantir baixo acoplamento e alta coesão, sendo composta pelos seguintes projetos:

### ApiProcessamento
Responsável pelo núcleo da aplicação:
- Implementa regras de negócio  
- Realiza validações dos dados recebidos  
- Gerencia a persistência no banco de dados `banco_sensores.db`  
- Disponibiliza endpoints REST para consumo externo  

### SensorSimulator
Aplicação Console responsável por simular um dispositivo industrial:
- Gera dados randômicos de sensores  
- Simula sinais de Temperatura, Pressão, Umidade e Vibração  
- Realiza requisições HTTP do tipo POST para envio dos dados à API  

### SensorInterface
Aplicação Desktop desenvolvida em WPF:
- Consome os dados da API via requisições GET  
- Exibe as informações em tempo quase real  
- Apresenta os dados em componentes visuais como DataGrid  
- Implementa o padrão MVVM para separação de responsabilidades  

### Shared
Biblioteca de classes compartilhada:
- Contém a entidade `SensorData`  
- Garante padronização no contrato de dados entre os módulos  
- Evita redundância e inconsistências entre projetos  

---

## Fluxo da Aplicação

1. O SensorSimulator gera leituras de sensores (Temperatura, Pressão, Umidade e Vibração).  
2. Os dados são enviados para a API por meio de requisições HTTP do tipo POST.  
3. A ApiProcessamento valida os dados recebidos, verificando principalmente se a temperatura está dentro do limite de segurança (máximo de 80°C).  
4. Caso os dados sejam válidos, são persistidos de forma assíncrona no banco SQLite.  
5. A SensorInterface realiza requisições GET para recuperar os dados armazenados.  
6. As informações são exibidas ao usuário para monitoramento em tempo real.  

---

## Instruções para Execução

1. Abrir a solução no Visual Studio.  
2. Compilar todos os projetos.  
3. Iniciar o projeto ApiProcessamento. O banco de dados será criado automaticamente na primeira execução.  
4. Executar o SensorSimulator para iniciar a geração e envio de dados.  
5. Executar o SensorInterface para visualizar os dados coletados.  

---

## Documentação da API

A documentação interativa da API está disponível via Swagger no endereço:

https://localhost:7205/swagger/index.html


Através dessa interface é possível:
- Visualizar todos os endpoints disponíveis  
- Testar requisições diretamente no navegador  
- Consultar os modelos de dados utilizados  

---

## Boas Práticas e Requisitos Implementados

- Separação de Preocupações: Utilização do padrão MVVM na interface e divisão em camadas na API.  
- Integridade de Dados: Validação no servidor para impedir o armazenamento de dados fora dos limites aceitáveis.  
- Escalabilidade: Estrutura modular que permite expansão para novos sensores.  
- Tratamento de Exceções: Implementação de blocos try-catch na interface para lidar com falhas de comunicação com a API.  
- Documentação via Código: Uso de comentários XML para geração automática da documentação no Swagger.  

---

## Considerações Finais

O SIMI demonstra, na prática, a integração entre diferentes camadas de um sistema distribuído, simulando um cenário industrial real. A solução atende aos requisitos propostos, garantindo organização, confiabilidade e facilidade de manutenção, além de permitir futuras expansões funcionais.
