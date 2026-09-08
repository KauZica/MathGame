namespace MathGame
{
    public partial class MainPage : ContentPage
    {
        int iNumero1 = 0;
        int iOperacao = 0;
        int iNumero2 = 0;

        float fRespostaCorreta = 0.0f;

        int iQuantidadeAcertos = 0;
        int iQuantidadeErros = 0;
        int iQuestaoAtual = 0;
        int iPontos = 0;
        int iTempo = 30;
        int iNivel = 1;

        bool bJogoIniciado = false;
        bool bProcessandoResposta = false;

        Random aleatorio = new Random();
        IDispatcherTimer temporizador;

        public MainPage()
        {
            InitializeComponent();

            // Configura o temporizador do jogo
            temporizador = Dispatcher.CreateTimer();
            temporizador.Interval = TimeSpan.FromSeconds(1);
            temporizador.Tick += AoPassarTempo;
        }

        private async void AoClicarIniciar(
            object objeto,
            EventArgs evento)
        {
            // Confere se pelo menos uma operação foi selecionada
            if (caixaAdicao.IsChecked == false &&
                caixaSubtracao.IsChecked == false &&
                caixaMultiplicacao.IsChecked == false &&
                caixaDivisao.IsChecked == false)
            {
                await DisplayAlertAsync(
                    "ATENÇÃO",
                    "Selecione pelo menos uma operação!",
                    "OK");

                return;
            }

            iQuantidadeAcertos = 0;
            iQuantidadeErros = 0;
            iQuestaoAtual = 1;
            iPontos = 0;
            iTempo = 30;

            iNivel = seletorNivel.SelectedIndex + 1;

            if (iNivel <= 0)
            {
                iNivel = 1;
            }

            textoAcertos.Text = "Acertos: 0";
            textoErros.Text = "Erros: 0";
            textoPontos.Text = "Pontos: 0";

            barraProgressoPartida.Progress = 0;

            bJogoIniciado = true;
            bProcessandoResposta = false;

            seletorNivel.IsEnabled = false;
            caixaAdicao.IsEnabled = false;
            caixaSubtracao.IsEnabled = false;
            caixaMultiplicacao.IsEnabled = false;
            caixaDivisao.IsEnabled = false;

            botaoIniciar.IsEnabled = false;
            botaoConferir.IsEnabled = true;

            textoResultado.Text = "Digite a resposta";
            textoResultado.TextColor = Colors.Black;

            GerarJogo();
        }

        private async void AoClicarConferir(
            object objeto,
            EventArgs evento)
        {
            if (bJogoIniciado == false ||
                bProcessandoResposta == true)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(entradaResposta.Text))
            {
                await DisplayAlertAsync(
                    "ERRO",
                    "Digite uma resposta!",
                    "OK");

                return;
            }

            float fRespostaDigitada = 0.0f;

            if (float.TryParse(
                entradaResposta.Text,
                out fRespostaDigitada) == false)
            {
                await DisplayAlertAsync(
                    "ERRO",
                    "Digite um número válido!",
                    "OK");

                return;
            }

            bProcessandoResposta = true;
            temporizador.Stop();

            if (fRespostaDigitada == fRespostaCorreta)
            {
                iQuantidadeAcertos++;

                // Calcula os pontos pela dificuldade e pelo tempo restante
                int iPontosDificuldade = iNivel * 10;
                int iBonusVelocidade = iTempo;

                iPontos = iPontos +
                          iPontosDificuldade +
                          iBonusVelocidade;

                textoAcertos.Text =
                    $"Acertos: {iQuantidadeAcertos}";

                textoPontos.Text =
                    $"Pontos: {iPontos}";

                textoResultado.Text = "Resposta correta!";
                textoResultado.TextColor = Colors.Green;

                imagemResultado.Source = "win.png";
            }
            else
            {
                iQuantidadeErros++;

                textoErros.Text =
                    $"Erros: {iQuantidadeErros}";

                textoResultado.Text =
                    $"Resposta incorreta! Correto: {fRespostaCorreta}";

                textoResultado.TextColor = Colors.Red;

                imagemResultado.Source = "loose.png";
            }

            await Task.Delay(1500);

            await IrParaProximaQuestao();
        }

        private async void AoPassarTempo(
            object objeto,
            EventArgs evento)
        {
            if (bJogoIniciado == false ||
                bProcessandoResposta == true)
            {
                return;
            }

            iTempo--;

            AtualizarTempo();

            if (iTempo <= 0)
            {
                bProcessandoResposta = true;
                temporizador.Stop();

                iQuantidadeErros++;

                textoErros.Text =
                    $"Erros: {iQuantidadeErros}";

                textoResultado.Text =
                    $"Tempo esgotado! Correto: {fRespostaCorreta}";

                textoResultado.TextColor = Colors.Red;

                imagemResultado.Source = "loose.png";

                await Task.Delay(1500);

                // Passa automaticamente para a próxima questão
                await IrParaProximaQuestao();
            }
        }

        private async Task IrParaProximaQuestao()
        {
            if (iQuestaoAtual >= 10)
            {
                await FinalizarPartida();
                return;
            }

            iQuestaoAtual++;
            bProcessandoResposta = false;

            GerarJogo();
        }

        private async Task FinalizarPartida()
        {
            temporizador.Stop();

            bJogoIniciado = false;
            bProcessandoResposta = false;

            botaoConferir.IsEnabled = false;
            botaoIniciar.IsEnabled = true;
            botaoIniciar.Text = "Jogar Novamente";

            seletorNivel.IsEnabled = true;
            caixaAdicao.IsEnabled = true;
            caixaSubtracao.IsEnabled = true;
            caixaMultiplicacao.IsEnabled = true;
            caixaDivisao.IsEnabled = true;

            barraProgressoPartida.Progress = 1;

            textoQuestao.Text = "Partida finalizada";
            textoResultado.Text = "Veja suas estatísticas";
            textoResultado.TextColor = Colors.Blue;

            imagemResultado.Source = "question.png";

            string sClassificacao;

            if (iQuantidadeAcertos >= 9)
            {
                sClassificacao = "Excelente";
            }
            else if (iQuantidadeAcertos >= 7)
            {
                sClassificacao = "Muito bom";
            }
            else if (iQuantidadeAcertos >= 5)
            {
                sClassificacao = "Bom";
            }
            else
            {
                sClassificacao = "Precisa praticar";
            }

            string sMensagem =
                $"Acertos: {iQuantidadeAcertos}\n" +
                $"Erros: {iQuantidadeErros}\n" +
                $"Pontos: {iPontos}\n" +
                $"Classificação: {sClassificacao}";

            await DisplayAlertAsync(
                "Resultado Final",
                sMensagem,
                "OK");
        }

        public void GerarJogo()
        {
            int iNumeroMaximo = 10;

            if (iNivel == 2)
            {
                iNumeroMaximo = 50;
            }
            else if (iNivel == 3)
            {
                iNumeroMaximo = 100;
            }

            do
            {
                iOperacao = aleatorio.Next(1, 5);
            }
            while (OperacaoFoiSelecionada(iOperacao) == false);

            iNumero1 = aleatorio.Next(1, iNumeroMaximo + 1);
            iNumero2 = aleatorio.Next(1, iNumeroMaximo + 1);

            switch (iOperacao)
            {
                case 1:
                    fRespostaCorreta = iNumero1 + iNumero2;
                    textoOperacao.Text = "+";
                    break;

                case 2:
                    if (iNumero1 < iNumero2)
                    {
                        int iAuxiliar = iNumero1;
                        iNumero1 = iNumero2;
                        iNumero2 = iAuxiliar;
                    }

                    fRespostaCorreta = iNumero1 - iNumero2;
                    textoOperacao.Text = "-";
                    break;

                case 3:
                    fRespostaCorreta = iNumero1 * iNumero2;
                    textoOperacao.Text = "×";
                    break;

                case 4:
                    // Gera uma divisão com resultado inteiro
                    iNumero2 = aleatorio.Next(
                        1,
                        iNumeroMaximo + 1);

                    int iMaiorQuociente =
                        iNumeroMaximo / iNumero2;

                    if (iMaiorQuociente < 1)
                    {
                        iMaiorQuociente = 1;
                    }

                    int iQuociente = aleatorio.Next(
                        1,
                        iMaiorQuociente + 1);

                    iNumero1 = iNumero2 * iQuociente;
                    fRespostaCorreta = iQuociente;

                    textoOperacao.Text = "÷";
                    break;
            }

            textoNumero1.Text =
                Convert.ToString(iNumero1);

            textoNumero2.Text =
                Convert.ToString(iNumero2);

            entradaResposta.Text = "";

            imagemResultado.Source = "question.png";

            textoQuestao.Text =
                $"Questão {iQuestaoAtual} de 10";

            barraProgressoPartida.Progress =
                Convert.ToDouble(iQuestaoAtual) / 10;

            textoResultado.Text = "Digite a resposta";
            textoResultado.TextColor = Colors.Black;

            iTempo = 30;

            AtualizarTempo();

            temporizador.Start();

            entradaResposta.Focus();
        }

        private bool OperacaoFoiSelecionada(int iOperacaoEscolhida)
        {
            if (iOperacaoEscolhida == 1 &&
                caixaAdicao.IsChecked)
            {
                return true;
            }

            if (iOperacaoEscolhida == 2 &&
                caixaSubtracao.IsChecked)
            {
                return true;
            }

            if (iOperacaoEscolhida == 3 &&
                caixaMultiplicacao.IsChecked)
            {
                return true;
            }

            if (iOperacaoEscolhida == 4 &&
                caixaDivisao.IsChecked)
            {
                return true;
            }

            return false;
        }

        private void AtualizarTempo()
        {
            textoTempo.Text = $"Tempo: {iTempo}";

            barraTempo.Progress =
                Convert.ToDouble(iTempo) / 30;

            if (iTempo <= 5)
            {
                textoTempo.TextColor = Colors.Red;
                barraTempo.ProgressColor = Colors.Red;
            }
            else if (iTempo <= 10)
            {
                textoTempo.TextColor = Colors.Orange;
                barraTempo.ProgressColor = Colors.Orange;
            }
            else
            {
                textoTempo.TextColor = Colors.Green;
                barraTempo.ProgressColor = Colors.Green;
            }
        }

        private void AoMudarResposta(
            object objeto,
            TextChangedEventArgs evento)
        {
            string sTextoDigitado =
                evento.NewTextValue ?? "";

            string sSomenteNumeros = "";

            foreach (char cCaractere in sTextoDigitado)
            {
                if (char.IsDigit(cCaractere))
                {
                    sSomenteNumeros =
                        sSomenteNumeros + cCaractere;
                }
            }

            if (sTextoDigitado != sSomenteNumeros)
            {
                entradaResposta.Text = sSomenteNumeros;
            }
        }
    }
}