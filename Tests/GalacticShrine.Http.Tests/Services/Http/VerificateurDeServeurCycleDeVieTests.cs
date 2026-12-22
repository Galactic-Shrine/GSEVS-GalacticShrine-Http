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

public sealed class VerificateurDeServeurCycleDeVieTests {

  [Fact(DisplayName = "Verificateur De Serveur Cycle De Vie | Constructeur | Expose Adresse Du Serveur")]
  public void Constructeur_ExposeAdresseDuServeur() {
    using var verificateur = new VerificateurDeServeurGalactic("https://galactic-shrine.com/health", Active: false);

    Assert.Equal(new Uri("https://galactic-shrine.com/health"), verificateur.AdresseDuServeur);
  }

  [Theory(DisplayName = "Resultat Verification Serveur Event Args | Constructeur | Expose Est En Ligne")]
  [InlineData(true)]
  [InlineData(false)]
  public void ResultatVerificationServeurEventArgs_Constructeur_ExposeEstEnLigne(bool estEnLigne) {
    var args = new ResultatVerificationServeurEventArgsGalactic(estEnLigne);

    Assert.Equal(estEnLigne, args.EstEnLigne);
  }

  [Fact(DisplayName = "Verificateur De Serveur Cycle De Vie | Demarrer Puis Arreter | Ne Leve Pas Exception")]
  public void DemarrerPuisArreter_NeLevePasException() {
    using var verificateur = new VerificateurDeServeurGalactic("https://galactic-shrine.com/health", Active: false, Intervalle: 60_000);

    verificateur.Demarrer();
    verificateur.Arreter();
  }

  [Fact(DisplayName = "Arreter | Quand Le Timer Nest Pas Demarre | Ne Leve Pas Exception")]
  public void Arreter_QuandLeTimerNestPasDemarre_NeLevePasException() {
    using var verificateur = new VerificateurDeServeurGalactic("https://galactic-shrine.com/health", Active: false);

    verificateur.Arreter();
  }

  [Fact(DisplayName = "Verificateur De Serveur Cycle De Vie | Dispose | Double Appel Ne Leve Pas Exception")]
  public void Dispose_DoubleAppelNeLevePasException() {
    var verificateur = new VerificateurDeServeurGalactic("https://galactic-shrine.com/health", Active: false);

    verificateur.Dispose();
    verificateur.Dispose();
  }

  [Fact(DisplayName = "Verificateur De Serveur Cycle De Vie | Demarrer Apres Dispose | Leve Object Disposed Exception")]
  public void DemarrerApresDispose_LeveObjectDisposedException() {
    var verificateur = new VerificateurDeServeurGalactic("https://galactic-shrine.com/health", Active: false);
    verificateur.Dispose();

    Assert.Throws<ObjectDisposedException>(() => verificateur.Demarrer());
  }

  [Fact(DisplayName = "Verificateur De Serveur Cycle De Vie | Arreter Apres Dispose | Leve Object Disposed Exception")]
  public void ArreterApresDispose_LeveObjectDisposedException() {
    var verificateur = new VerificateurDeServeurGalactic("https://galactic-shrine.com/health", Active: false);
    verificateur.Dispose();

    Assert.Throws<ObjectDisposedException>(() => verificateur.Arreter());
  }
}
