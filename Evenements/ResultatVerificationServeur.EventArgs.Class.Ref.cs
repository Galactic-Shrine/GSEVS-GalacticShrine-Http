/**
 * Copyright © 2023-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2023-2026, Galactic-Shrine - Tous droits réservés.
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
using System;

namespace GalacticShrine.Evenements {

	/**
	 * <summary>
	 *   [FR] Informations associées à l'événement de vérification du serveur.
	 *   [EN] Information associated with the server verification event.
	 * </summary>
	 **/
	public sealed class ResultatVerificationServeurEventArgs : EventArgs {

		/**
		 * <summary>
		 *   [FR] Indique si le serveur est en ligne.
		 *   [EN] Indicates whether the server is online.
		 * </summary>
		 **/
		public bool EstEnLigne { get; }

		/**
		 * <summary>
		 *   [FR] Initialise une nouvelle instance des arguments de l'événement.
		 *   [EN] Initializes a new instance of the event arguments.
		 * </summary>
		 * <param name="ServeurEnLigne">
		 *   [FR] Indique si le serveur est en ligne.
		 *   [EN] Indicates whether the server is online.
		 * </param>
		 **/
		public ResultatVerificationServeurEventArgs(bool ServeurEnLigne) => EstEnLigne = ServeurEnLigne;
	}
}
