using MauiAppMinhasCompras.Models;
using System.Collections.ObjectModel;

namespace MauiAppMinhasCompras.Views;

public partial class ListaProduto : ContentPage
{
    // ObservableCollection: diferente de uma List comum, 
    // atualiza automaticamente a interface quando itens são adicionados ou removidos.
    ObservableCollection<Produto> lista = new ObservableCollection<Produto>();

    public ListaProduto()
    {
        InitializeComponent();

        // Ligamos a ObservableCollection à ListView.
        lst_produtos.ItemsSource = lista;
    }

    protected async override void OnAppearing()
    {
        // Ao abrir a página, carregamos os produtos do banco e adicionamos na lista.
        List<Produto> tmp = await App.Db.GetAll();
        tmp.ForEach(i => lista.Add(i));
    }

    // Evento chamado quando o texto do SearchBar é alterado.
    private async void txt_search_TextChanged(object sender, TextChangedEventArgs e)
    {
        string q = e.NewTextValue; // Texto digitado pelo usuário.

        lista.Clear(); // Limpamos a lista antes de aplicar o filtro.

        // Chamamos o método Search no banco de dados para buscar pelo termo.
        List<Produto> tmp = await App.Db.Search(q);

        // Adicionamos os resultados encontrados de volta na ObservableCollection.
        tmp.ForEach(i => lista.Add(i));

        // Esse processo faz a busca dinâmica em tempo real.
    }

    private void ToolbarItem_Clicked(object sender, EventArgs e)
    {
        try
        {
            Navigation.PushAsync(new Views.NovoProduto());
        }
        catch (Exception ex)
        {
            DisplayAlert("Ops", ex.Message, "OK");
        }
    }

    private void ToolbarItem_Clicked_1(object sender, EventArgs e)
    {
        double soma = lista.Sum(i => i.Total);

        string msg = $"O total é {soma:C}";

        DisplayAlert("Total dos Produtos", msg, "OK");
    }

    private async void MenuItem_Clicked(object sender, EventArgs e)
    {
        var menuItem = sender as MenuItem;
        var produto = menuItem?.CommandParameter as Produto;

        if (produto != null)
        {
            bool confirm = await DisplayAlert(
                "Confirmação",
                $"Deseja excluir '{produto.Descricao}'?",
                "Sim",
                "Não"
            );

            if (confirm)
            {
                await App.Db.Delete(produto.Id);
                lista.Remove(produto); // Remove também da tela.
            }
        }
    }

    private async void BotaoRemover_Clicked(object sender, EventArgs e)
    {
        var btn = sender as Button;
        var produto = btn.CommandParameter as Produto;

        if (produto != null)
        {
            bool confirm = await DisplayAlert("Confirmação",
                $"Deseja realmente excluir '{produto.Descricao}'?", "Sim", "Não");

            if (confirm)
            {
                await App.Db.Delete(produto.Id);
                lista.Remove(produto); // Atualiza a interface automaticamente.
            }
        }
    }
}
