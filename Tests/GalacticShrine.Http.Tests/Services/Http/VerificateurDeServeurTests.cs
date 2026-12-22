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

public sealed class VerificateurDeServeurTests {

	[Theory(DisplayName = "Constructeur | Avec Adresse Invalide | Leve Gs Argument Exception")]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("   ")]
	[InlineData("ftp://galactic-shrine.com")]
	[InlineData("galactic-shrine.com")]
	public void Constructeur_AvecAdresseInvalide_LeveGsArgumentException(string? Adresse) {

		Assert.Throws<GsArgumentException>(() => new VerificateurDeServeurGalactic(Adresse!, Active: false));
	}

	[Fact(DisplayName = "Constructeur | Avec Intervalle Invalide | Leve Argument Out Of Range Exception")]
	public void Constructeur_AvecIntervalleInvalide_LeveArgumentOutOfRangeException() {

		Assert.Throws<ArgumentOutOfRangeException>(() => new VerificateurDeServeurGalactic("https://galactic-shrine.com", Active: false, Intervalle: 0));
	}

	[Fact(DisplayName = "Verifier Maintenant Async | Avec Code Succes | Retourne True Et Declenche Evenement")]
	public async Task VerifierMaintenantAsync_AvecCodeSucces_RetourneTrueEtDeclencheEvenement() {

		var Gestionnaire = new GestionnaireHttpFake(HttpStatusCode.OK);
		using var Client = new HttpClient(Gestionnaire);
		using var Verificateur = new VerificateurDeServeurGalactic("https://galactic-shrine.com/health", Client, Active: false);
		bool? DernierEtat = null;
		Verificateur.ServeurVerifie += (_, Evenement) => DernierEtat = Evenement.EstEnLigne;

		bool Resultat = await Verificateur.VerifierMaintenantAsync();

		Assert.True(Resultat);
		Assert.True(DernierEtat);
		Assert.Equal(1, Gestionnaire.NombreDeDemandes);
		Assert.Equal(new Uri("https://galactic-shrine.com/health"), Gestionnaire.DerniereAdresse);
	}

	[Fact(DisplayName = "Verifier Maintenant Async | Avec Code Erreur | Retourne False Et Declenche Evenement")]
	public async Task VerifierMaintenantAsync_AvecCodeErreur_RetourneFalseEtDeclencheEvenement() {

		var Gestionnaire = new GestionnaireHttpFake(HttpStatusCode.InternalServerError);
		using var Client = new HttpClient(Gestionnaire);
		using var Verificateur = new VerificateurDeServeurGalactic("https://galactic-shrine.com/health", Client, Active: false);
		bool? DernierEtat = null;
		Verificateur.ServeurVerifie += (_, Evenement) => DernierEtat = Evenement.EstEnLigne;

		bool Resultat = await Verificateur.VerifierMaintenantAsync();

		Assert.False(Resultat);
		Assert.False(DernierEtat);
	}

	[Fact(DisplayName = "Verifier Maintenant Async | Avec Exception Http | Retourne False Et Declenche Evenement")]
	public async Task VerifierMaintenantAsync_AvecExceptionHttp_RetourneFalseEtDeclencheEvenement() {

		var Gestionnaire = new GestionnaireHttpFake(new HttpRequestException("Erreur reseau"));
		using var Client = new HttpClient(Gestionnaire);
		using var Verificateur = new VerificateurDeServeurGalactic("https://galactic-shrine.com/health", Client, Active: false);
		bool? DernierEtat = null;
		Verificateur.ServeurVerifie += (_, Evenement) => DernierEtat = Evenement.EstEnLigne;

		bool Resultat = await Verificateur.VerifierMaintenantAsync();

		Assert.False(Resultat);
		Assert.False(DernierEtat);
	}

	[Fact(DisplayName = "Verificateur De Serveur | Dispose Async | Rend L Instance Inutilisable")]
	public async Task DisposeAsync_RendLInstanceInutilisable() {

		var Gestionnaire = new GestionnaireHttpFake(HttpStatusCode.OK);
		using var Client = new HttpClient(Gestionnaire);
		var Verificateur = new VerificateurDeServeurGalactic("https://galactic-shrine.com/health", Client, Active: false);

		await Verificateur.DisposeAsync();

		Assert.Throws<ObjectDisposedException>(() => Verificateur.Demarrer());
		await Assert.ThrowsAsync<ObjectDisposedException>(() => Verificateur.VerifierMaintenantAsync());
	}

	[Fact(DisplayName = "Dispose | Avec Client Injecte | Ne Dispose Pas Le Client")]
	public async Task Dispose_AvecClientInjecte_NeDisposePasLeClient() {

		var Gestionnaire = new GestionnaireHttpFake(HttpStatusCode.OK);
		using var Client = new HttpClient(Gestionnaire);
		using(var Verificateur = new VerificateurDeServeurGalactic("https://galactic-shrine.com/health", Client, Active: false)) {

			Verificateur.Dispose();
		}

		HttpResponseMessage Reponse = await Client.GetAsync("https://galactic-shrine.com/health");

		Assert.Equal(HttpStatusCode.OK, Reponse.StatusCode);
	}

	private sealed class GestionnaireHttpFake : HttpMessageHandler {

		private readonly HttpStatusCode? _CodeStatut;
		private readonly Exception? _Exception;

		public int NombreDeDemandes { get; private set; }
		public Uri? DerniereAdresse { get; private set; }

		public GestionnaireHttpFake(HttpStatusCode CodeStatut) {

			_CodeStatut = CodeStatut;
		}

		public GestionnaireHttpFake(Exception Exception) {

			_Exception = Exception;
		}

		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage Requete, CancellationToken CancellationToken) {

			NombreDeDemandes++;
			DerniereAdresse = Requete.RequestUri;

			if(_Exception is not null) {

				throw _Exception;
			}

			return Task.FromResult(new HttpResponseMessage(_CodeStatut ?? HttpStatusCode.OK));
		}
	}
}
