# Exemplos para testes manuais do GitCosmos

Estes arquivos são dados de exemplo para operações Git. Não formam uma aplicação executável e não exigem instalação de pacotes.

## Primeiro uso

1. No GitCosmos, atualize o estado do repositório.
2. Confira os arquivos novos e as subpastas em Unstaged.
3. Abra um arquivo e use Selecionar linhas para preparar apenas algumas linhas.
4. Confira Staged e Unstaged; faça Unstage da seleção para desfazer a preparação.
5. Prepare todos os exemplos e faça um commit pela interface quando desejar criar uma base.

Sugestão de primeiro commit: `test: add sample code for manual GitCosmos testing`.

## Depois do primeiro commit

- Altere uma constante no início e uma mensagem no final de um arquivo para visualizar blocos separados no diff.
- Remova um método e adicione outro para testar linhas adicionadas e removidas.
- Prepare só uma alteração, depois edite outra linha do mesmo arquivo: ele deverá aparecer em Staged e Unstaged.
- Remova um dos exemplos já commitados para conferir o indicador vermelho de remoção.
- Renomeie um arquivo já commitado para conferir a detecção de renomeação.
- Crie uma branch pela interface, faça alterações e commits nela e compare o histórico.
- Use somente estes arquivos de exemplo para experimentos que alterem ou removam conteúdo.

Nenhum stage, commit, push ou criação de branch foi executado durante a geração destes exemplos.
