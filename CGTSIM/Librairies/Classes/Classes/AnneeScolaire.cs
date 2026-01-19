using System;
using System.ComponentModel;
using System.Text;

namespace CustomAnneeScolaire
{
	/// <summary>
	/// Classe personnalisée pour la gestion des années scolaires
	/// </summary>
	public class AnneeScolaire
	{
		private DateTime _StartDate, _EndDate;
		private string _StartYear;
		private int _RangeValue;

		/// <summary>
		/// Identifie la date de début de l'année scolaire
		/// </summary>
		[Description("Identifie la date de début de l'année scolaire")]
		[Category("Custom")]
		[DefaultValue(null)]
		public DateTime StartDate
		{
			get { return _StartDate; }
		}

		/// <summary>
		/// Identifie la date de fin de l'année scolaire
		/// </summary>
		[Description("Identifie la date de fin de l'année scolaire")]
		[Category("Custom")]
		[DefaultValue(null)]
		public DateTime EndDate
		{
			get { return _EndDate; }
		}

		/// <summary>
		/// Identifie l'année scolaire au long sous la forme d'un entier
		/// </summary>
		[Description("Identifie l'année scolaire au long sous la forme d'un entier")]
		[Category("Custom")]
		[DefaultValue(null)]
		public int Rangevalue
		{
			get { return _RangeValue; }
		}

		/// <summary>
		/// Identifie l'année de départ sous forme de caractère
		/// </summary>
		[Description("Identifie l'année de départ sous forme de caractère")]
		[Category("Custom")]
		[DefaultValue(null)]
		public string StartYear
		{
			get { return _StartYear; }
		}

		/// <summary>
		/// Constructeur de la classe
		/// </summary>
		/// <param name="date">Date comprise dans l'année scolaire</param>
		public AnneeScolaire(DateTime date)	: this(date > new DateTime(DateTime.Today.Year, 6, 30) ? DateTime.Today.Year : DateTime.Today.AddYears(-1).Year)
		{
		}

		/// <summary>
		/// Constructeur de la classe
		/// </summary>
		/// <param name="anScol">Année de début (yyyy) ou année scolaire au long (yyyyYYYY)</param>
		public AnneeScolaire(int anScol)
		{
			// On ne conserve seulement les 4 premiers caractères
			int annee = int.Parse(anScol.ToString().Substring(0, 4));

			_StartDate = new DateTime(annee, 7, 1);
			_EndDate = new DateTime(annee + 1, 6, 30);

			_StartYear = annee.ToString();
			_RangeValue = (annee * 10000) + annee + 1;
		}

		/// <summary>
		/// Override de la méthode "ToString"
		/// On ajoute un tiret au milieu de l'intervalle de l'année scolaire
		/// </summary>
		public override string ToString()
		{
			return _RangeValue.ToString().Insert(4, "-");
		}

	}
}
