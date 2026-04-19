# 🐦 Flappy Bird Clone (Unity + C#)

Um clone simples de Flappy Bird desenvolvido na Unity como exercício prático de aprendizado em C# e lógica de gameplay.

## 📌 Sobre o projeto

Este projeto foi desenvolvido com **escopo reduzido** e foco total em aprendizado.
A ideia foi implementar um loop de jogo completo em poucas horas (aproximadamente **4 horas de desenvolvimento**), explorando conceitos básicos da Unity como:

* Física 2D
* Detecção de colisão
* Instanciação de objetos
* Manipulação de UI
* Gerenciamento de cena
* Organização de scripts

O projeto serve como base para um projeto futuro mais estruturado e que irá utilizar diversas tecnologias diferentes incluindo Unity e C#.

---

## 🎮 Mecânicas implementadas

### 🕹️ Movimento do jogador

O jogador permanece fixo no eixo X e pode apenas se movimentar no eixo Y através de um impulso (pulo).

* Input: tecla **Espaço**
* Movimento baseado em física usando `Rigidbody2D`
* Gravidade sempre ativa

A força do pulo é configurada através de um componente separado (`EntityStats`), permitindo maior flexibilidade.

---

### ☠️ Sistema de morte (Game Over)

O jogador morre ao colidir com obstáculos.

* Detecção via `OnTriggerEnter2D`
* Ao morrer:

  * O script de movimento é desativado
  * O estado `isDead` é atualizado
  * A tela de Game Over é exibida

A UI é controlada pelo script `HUD`, que monitora o estado do jogador.

---

### 🔁 Restart (Play Again)

O botão de "Play Again" recarrega a cena atual:

---

### 🧱 Obstáculos

Os obstáculos são gerados dinamicamente e se movem da direita para a esquerda.

#### Spawn:

* Instanciados a cada intervalo de tempo
* Posição Y aleatória dentro de um range

#### Limpeza:

* Cada obstáculo é destruído após 10 segundos para evitar acúmulo na memória

---

### ⏱️ Sistema de cooldown (spawn)

O spawn dos obstáculos é controlado manualmente por um sistema de cooldown:

* Enquanto o tempo > 0 → não cria obstáculo
* Quando chega a 0 → cria e reseta o tempo

---

### 🧮 Sistema de pontuação

A pontuação é controlada pelo próprio jogador (`EntityStats`).

* Ao passar por um trigger de pontuação

* O HUD atualiza o valor na tela em tempo real

---

## 🧠 Estrutura dos scripts

### `PlayerMovement`

Responsável pelo input e aplicação de força no jogador.

### `EntityStats`

Armazena:

* força do pulo
* estado de vida
* pontuação

Também controla:

* morte
* incremento de score

---

### `ObstacleManager`

Responsável por:

* spawn de obstáculos
* controle de tempo (cooldown)

---

### `Obstacle`

Movimenta os obstáculos constantemente para a esquerda.

---

### `HUD`

Controla:

* exibição da pontuação
* tela de Game Over
* reinício do jogo

---

## 🧪 Decisões de implementação

Algumas decisões foram tomadas visando simplicidade e velocidade:

* Uso de um script (`EntityStats`) como ponto central de dados do jogador
* Sistema de spawn manual em vez de coroutines
* Lógica de pontuação baseada em colisão com trigger
* Separação simples entre lógica de gameplay e UI

---

## 🚧 Possíveis melhorias futuras

Se esse projeto evoluir, alguns próximos passos naturais seriam:

* Adicionar sprites e animações
* Implementar efeitos sonoros
* Melhorar o sistema de dificuldade (spawn dinâmico baseado em score)
* Pooling de objetos ao invés de Instantiate/Destroy
* Sistema de menus mais completo
* Suporte a mobile (touch input)

---

## 🎯 Objetivo final

Este projeto não tem como objetivo ser um jogo finalizado, mas sim servir como:

> 🧱 **bloco de construção** para projetos maiores
> 🧠 **treino de lógica e arquitetura**
> ⚡ **execução rápida de ideias**
