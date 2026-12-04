using Xunit;

// O ConfiguradorSistema guarda dados estáticos (compartilhados). Se os testes rodassem
// ao mesmo tempo, um teste que cria veículos mudaria o contador de outro teste.
// Por isso os testes rodam um de cada vez.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
