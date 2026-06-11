using System.Linq;
using System.Threading.Tasks;

namespace AppJogoDaVelha
{
    public partial class MainPage : ContentPage
    {
        string vez = "X"; // X always starts

        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            MakeMove(btn);

            var winner = CheckForWinner();
            if (!string.IsNullOrEmpty(winner))
            {
                await DisplayAlert("Fim de jogo", winner == "X" ? "Jogador X ganhou!" : "Jogador O ganhou!", "OK");
                Zerar();
                return;
            }

            if (IsBoardFull())
            {
                await DisplayAlert("Fim de jogo", "Deu velha!", "OK");
                Zerar();
                return;
            }

            // Simples IA que joga como O
            if (vez == "O")
            {
                await Task.Delay(300); // pequena pausa para parecer mais natural
                var empty = GetAllButtons().Where(b => string.IsNullOrEmpty(b.Text)).ToList();
                if (empty.Any())
                {
                    // Escolha aleatória simples
                    var rnd = new Random();
                    var escolha = empty[rnd.Next(empty.Count)];
                    MakeMove(escolha);

                    winner = CheckForWinner();
                    if (!string.IsNullOrEmpty(winner))
                    {
                        await DisplayAlert("Fim de jogo", winner == "X" ? "Jogador X ganhou!" : "Jogador O ganhou!", "OK");
                        Zerar();
                        return;
                    }

                    if (IsBoardFull())
                    {
                        await DisplayAlert("Fim de jogo", "Deu velha!", "OK");
                        Zerar();
                        return;
                    }
                }
            }
        }

        void MakeMove(Button btn)
        {
            if (btn == null || !btn.IsEnabled) return;

            btn.IsEnabled = false;
            btn.Text = vez;
            vez = vez == "X" ? "O" : "X";
        }

        string CheckForWinner()
        {
            // Linhas e colunas e diagonais
            var b = GetAllButtons();

            string[,] s = new string[3, 3]
            {
                { b[0].Text, b[1].Text, b[2].Text },
                { b[3].Text, b[4].Text, b[5].Text },
                { b[6].Text, b[7].Text, b[8].Text }
            };

            // Checar 3 em linha
            for (int i = 0; i < 3; i++)
            {
                if (!string.IsNullOrEmpty(s[i,0]) && s[i,0] == s[i,1] && s[i,1] == s[i,2]) return s[i,0];
                if (!string.IsNullOrEmpty(s[0,i]) && s[0,i] == s[1,i] && s[1,i] == s[2,i]) return s[0,i];
            }

            // Diagonais
            if (!string.IsNullOrEmpty(s[0,0]) && s[0,0] == s[1,1] && s[1,1] == s[2,2]) return s[0,0];
            if (!string.IsNullOrEmpty(s[0,2]) && s[0,2] == s[1,1] && s[1,1] == s[2,0]) return s[0,2];

            return string.Empty;
        }

        bool IsBoardFull()
        {
            return GetAllButtons().All(b => !string.IsNullOrEmpty(b.Text));
        }

        Button[] GetAllButtons()
        {
            // Ordem: 0..8 corresponde a:
            // btn10, btn11, btn12,
            // btn20, btn21, btn22,
            // btn30, btn31, btn32
            return new[] { btn10, btn11, btn12, btn20, btn21, btn22, btn30, btn31, btn32 };
        }

        void Zerar()
        {
            foreach (var btn in GetAllButtons())
            {
                btn.Text = string.Empty;
                btn.IsEnabled = true;
            }

            vez = "X";
        }
    }
}

/* Desafios:
 * Verificar se o X venceu - Certo
 * verificar se o O venceu - Certo
 * Verificar se deu velha - Certo
 * inserir uma IA simples para jogar contra o jogador - Certo
 */