# Validacao manual da Milestone 5

Rodada pela interface do GitCosmos no Chrome em 03/12/2026 e 04/12/2026.
Alteracoes restritas a GitCosmosTest1 e GitCosmosTest2. Nenhuma correcao no codigo do GitCosmos foi feita nesta rodada.

## Aprovados nesta rodada
- [x] Cherry-pick sem conflito: commit 83e281e4 na branch m5/qa-base.
- [x] Merge com conflito, resolver pelo editor, preparar e Continuar: f989c495 em m5/qa-left.
- [x] Abortar merge: m5/qa-merge-abort voltou ao SHA 672d4f85, sem MERGE_HEAD.
- [x] Merge sem fast-forward: 286efec3 em m5/qa-noff, com dois pais.
- [x] Squash: alteracao preparada e commit manual 84f4eb3e com um pai.
- [x] Rebase sem conflito: af67e096 em m5/qa-rebase-clean.
- [x] Rebase com conflito, resolver e Continuar: 4f43f98c em m5/qa-rebase-continue.
- [x] Abortar rebase: m5/qa-rebase-abort voltou ao SHA 672d4f85.
- [x] Cherry-pick conflitante, resolver e Continuar: 39f0bb50 em m5/qa-cherry-conflict.
- [x] Reset Hard: m5/qa-reset-hard em 8a7d12bf, arvore limpa.
- [x] Reset Soft: alteracao preservada em Staged; resultado preservado no commit b16a54ad.
- [x] Reset Mixed: alteracao preservada em Unstaged; resultado preservado em stash nomeado.
- [x] Rebase interativo com pick, reordenacao, squash, fixup e drop: m5/qa-interactive termina em e4a5206f com tres commits; sequence-5.txt ausente e demais arquivos preservados.
- [x] Edit + Stage + Amend + Continuar: m5/qa-edit termina em 0f7a55b, arvore limpa, sem rebase pendente.
- [x] Commit and Push rejeitado por divergencia: commit 9d7e05b8 preservado, sem duplicacao/retry. Remoto qa-local aponta apenas ao GitCosmosTest1.
- [x] Publicacao de tag rejeitada por hook: tag local m5-qa-hook-rejection preservada e ausente no remoto. Hook temporario removido.
- [x] Plano desatualizado: mudar HEAD depois da revisao foi rejeitado, pedindo nova revisao; qa-stale-head-change nao foi criado.
- [x] Aplicar stash com arvore limpa restaurou os arquivos novos e preservou a entrada.

## Falhas reproduzidas
- [ ] Aplicar stash com arquivos locais existentes: janela fecha sem aviso e sem aplicar. Entrada preservada. Reproduzido com stash de arquivos nao rastreados sobre caminhos ja presentes. Inspecao de codigo confirmou: Prepare rejeita working tree alterado antes de executar Git; BranchActionDialog fecha stashApply no finally e oculta error local. O dialog global recebe erros Git operacionais, nao essa validacao, resultando em fechamento silencioso.
- [ ] Reword no rebase interativo: falha no message.ps1 temporario com "fatal: Needed a single revision". Operacao abortada pela interface; backup e branch m5/qa-interactive-original preservam o original. O mesmo plano sem reword passou.

## Pendencias visuais e de mensagens
- [ ] Padronizar botoes do dialog Revisar resolucao de conflitos.
- [ ] Ajustar janela Merge conforme referencia futura do Fork, mantendo identidade Cosmic.
- [ ] Afastar setas dos selects cerca de 10px da borda direita.
- [ ] Mostrar indicadores push/pull alinhados a direita dos nomes de branches no sidebar.
- [ ] Tag existente e descrita como branch na mensagem de colisao.
- [ ] Apos falha de reword foi preciso atualizar estado local para aparecer recuperacao.
- [ ] Revisar informacoes genericas de Continuar: exibiu branch remota main/SHA fora do contexto do Edit, embora tenha concluido corretamente.
- [ ] Falha parcial de tag mostrou diagnostico Git, mas faltou aviso claro de que a tag local ja havia sido criada.

## Cenario para comparar no Fork
Repositorio: C:\Repos\ReposTestes\GitCosmosTest2
Branch de destino: m5/fork-conflict-target
Branch de origem: m5/fork-conflict-source
Arquivo: GitCosmosM5QA/conflict.txt
Destino contem value=left. Origem contem value=right. Base comum contem value=baseline.
No Fork, checkout do destino e Merge da origem. O conflito ainda nao foi iniciado nestas duas branches.
Os dois arquivos novos que ja existiam foram restaurados via stash apply; os stashes de preservacao continuam disponiveis.

## Nao validados separadamente
- [ ] Fast-forward-only e rejeicao de fast-forward-only em branches divergentes.
- [ ] Acao rapida Reword separada do rebase interativo (reword ja falhou dentro do plano).
- [ ] Reword com multiplas mensagens e continuidade apos conflito.
- [ ] Cancelamentos e falhas de rede/autenticacao reais (nenhum envio ao GitHub nesta rodada).