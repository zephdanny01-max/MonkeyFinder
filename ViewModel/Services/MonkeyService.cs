using System;

namespace MonkeyFinder.ViewModel.Services;

public class MonkeyService
{

    HttpClient httpClient;

    public MonkeyService()
    {
        this.httpClient = new HttpClient();
    }

}
