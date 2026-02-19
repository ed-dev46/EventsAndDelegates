using EventsDelegatesII;

Alerta alerta = new Alerta();
Botao botao = new Botao();

botao.Alertado += alerta.Alertar;

botao.Clique();
botao.Clique();
botao.Clique();
botao.Clique();
botao.Clique();
botao.Clique();
botao.Clique();
botao.Clique();