/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 *
 * This Source Code Form is subject to the terms of the Mozilla Public License, v. 2.0.
 * If a copy of the MPL was not distributed with this file, You can obtain one at https://mozilla.org/MPL/2.0/.
 * Modifications to this file must be shared under the same Mozilla Public License, v. 2.0.
 *
 * Cette Forme de Code Source est soumise aux termes de la Licence Publique Mozilla, version 2.0.
 * Si une copie de la MPL ne vous a pas été distribuée avec ce fichier, vous pouvez en obtenir une à l'adresse suivante : https://mozilla.org/MPL/2.0/.
 * Les modifications apportées à ce fichier doivent être partagées sous la même Licence Publique Mozilla, v. 2.0.
 **/

namespace GalacticShrine.Tests.Services.Http;

public sealed class VerificateurDeServeurAsyncTests {

  [Fact(DisplayName = "Verifier Maintenant Async | Avec Cancellation Token Annule | Retourne False Et Declenche Evenement")]
  public async Task VerifierMaintenantAsync_AvecCancellationTokenAnnule_RetourneFalseEtDeclencheEvenement() {
    using var client = new HttpClient(new GestionnaireHttpAnnulation());
    using var verificateur = new VerificateurDeServeurGalactic("https://galactic-shrine.com/health", client, Active: false);
    using var sourceAnnulation = new CancellationTokenSource();
    bool? dernierEtat = null;
    verificateur.ServeurVerifie += (_, evenement) => dernierEtat = evenement.EstEnLigne;
    sourceAnnulation.Cancel();

    bool resultat = await verificateur.VerifierMaintenantAsync(sourceAnnulation.Token);

    Assert.False(resultat);
    Assert.False(dernierEtat);
  }

  [Fact(DisplayName = "Verifier Maintenant Async | Apres Dispose | Leve Object Disposed Exception")]
  public async Task VerifierMaintenantAsync_ApresDispose_LeveObjectDisposedException() {
    using var client = new HttpClient(new GestionnaireHttpSucces());
    var verificateur = new VerificateurDeServeurGalactic("https://galactic-shrine.com/health", client, Active: false);
    verificateur.Dispose();

    await Assert.ThrowsAsync<ObjectDisposedException>(() => verificateur.VerifierMaintenantAsync());
  }

  private sealed class GestionnaireHttpAnnulation : HttpMessageHandler {

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage requete, CancellationToken cancellationToken) {
      if(cancellationToken.IsCancellationRequested) {
        return Task.FromCanceled<HttpResponseMessage>(cancellationToken);
      }

      return Task.FromException<HttpResponseMessage>(new TaskCanceledException());
    }
  }

  private sealed class GestionnaireHttpSucces : HttpMessageHandler {

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage requete, CancellationToken cancellationToken) {
      return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
    }
  }
}
