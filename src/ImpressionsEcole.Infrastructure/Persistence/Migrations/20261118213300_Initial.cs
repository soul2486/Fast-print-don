using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using NpgsqlTypes;

#nullable disable

namespace ImpressionsEcole.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Section",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nom = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Ordre = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Section", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TypeDocument",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nom = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TypeDocument", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Utilisateur",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nom = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Telephone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    PinHash = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Role = table.Column<short>(type: "smallint", nullable: false),
                    Actif = table.Column<bool>(type: "boolean", nullable: false),
                    DerniereConnexion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Utilisateur", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Matiere",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Nom = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Matiere", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Matiere_Section_SectionId",
                        column: x => x.SectionId,
                        principalTable: "Section",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Niveau",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Nom = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Ordre = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Niveau", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Niveau_Section_SectionId",
                        column: x => x.SectionId,
                        principalTable: "Section",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Demande",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AuteurId = table.Column<Guid>(type: "uuid", nullable: false),
                    MatiereId = table.Column<Guid>(type: "uuid", nullable: false),
                    TypeDocumentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Titre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Note = table.Column<string>(type: "text", nullable: true),
                    DateLimite = table.Column<DateOnly>(type: "date", nullable: true),
                    Statut = table.Column<short>(type: "smallint", nullable: false),
                    AnneeScolaire = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: false),
                    Trimestre = table.Column<short>(type: "smallint", nullable: false),
                    CreeeLe = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Recherche = table.Column<NpgsqlTsVector>(type: "tsvector", nullable: true, computedColumnSql: "to_tsvector('french'::regconfig, coalesce(\"Titre\", '') || ' ' || coalesce(\"Note\", ''))", stored: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Demande", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Demande_Matiere_MatiereId",
                        column: x => x.MatiereId,
                        principalTable: "Matiere",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Demande_TypeDocument_TypeDocumentId",
                        column: x => x.TypeDocumentId,
                        principalTable: "TypeDocument",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Demande_Utilisateur_AuteurId",
                        column: x => x.AuteurId,
                        principalTable: "Utilisateur",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Classe",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NiveauId = table.Column<Guid>(type: "uuid", nullable: false),
                    Nom = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    AnneeScolaire = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: false),
                    Active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Classe", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Classe_Niveau_NiveauId",
                        column: x => x.NiveauId,
                        principalTable: "Niveau",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Evenement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DemandeId = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<short>(type: "smallint", nullable: false),
                    AncienneValeur = table.Column<string>(type: "text", nullable: true),
                    NouvelleValeur = table.Column<string>(type: "text", nullable: true),
                    ParUtilisateurId = table.Column<Guid>(type: "uuid", nullable: false),
                    Le = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Evenement", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Evenement_Demande_DemandeId",
                        column: x => x.DemandeId,
                        principalTable: "Demande",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Evenement_Utilisateur_ParUtilisateurId",
                        column: x => x.ParUtilisateurId,
                        principalTable: "Utilisateur",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Fichier",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DemandeId = table.Column<Guid>(type: "uuid", nullable: false),
                    Role = table.Column<short>(type: "smallint", nullable: false),
                    NomOriginal = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    TypeMime = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Taille = table.Column<long>(type: "bigint", nullable: false),
                    NbPages = table.Column<int>(type: "integer", nullable: false),
                    Sha256 = table.Column<string>(type: "character(64)", fixedLength: true, maxLength: 64, nullable: false),
                    DHash = table.Column<long>(type: "bigint", nullable: true),
                    DriveFileId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    MiniatureDriveId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    AjouteLe = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fichier", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Fichier_Demande_DemandeId",
                        column: x => x.DemandeId,
                        principalTable: "Demande",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Affectation",
                columns: table => new
                {
                    Ligne = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UtilisateurId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClasseId = table.Column<Guid>(type: "uuid", nullable: false),
                    MatiereId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Affectation", x => x.Ligne);
                    table.ForeignKey(
                        name: "FK_Affectation_Classe_ClasseId",
                        column: x => x.ClasseId,
                        principalTable: "Classe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Affectation_Matiere_MatiereId",
                        column: x => x.MatiereId,
                        principalTable: "Matiere",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Affectation_Utilisateur_UtilisateurId",
                        column: x => x.UtilisateurId,
                        principalTable: "Utilisateur",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DemandeClasse",
                columns: table => new
                {
                    DemandeId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClasseId = table.Column<Guid>(type: "uuid", nullable: false),
                    NombreCopies = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DemandeClasse", x => new { x.DemandeId, x.ClasseId });
                    table.CheckConstraint("CK_DemandeClasse_Copies", "\"NombreCopies\" > 0");
                    table.ForeignKey(
                        name: "FK_DemandeClasse_Classe_ClasseId",
                        column: x => x.ClasseId,
                        principalTable: "Classe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DemandeClasse_Demande_DemandeId",
                        column: x => x.DemandeId,
                        principalTable: "Demande",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Affectation_ClasseId",
                table: "Affectation",
                column: "ClasseId");

            migrationBuilder.CreateIndex(
                name: "IX_Affectation_MatiereId",
                table: "Affectation",
                column: "MatiereId");

            migrationBuilder.CreateIndex(
                name: "IX_Affectation_UtilisateurId_ClasseId_MatiereId",
                table: "Affectation",
                columns: new[] { "UtilisateurId", "ClasseId", "MatiereId" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.CreateIndex(
                name: "IX_Classe_NiveauId_Nom_AnneeScolaire",
                table: "Classe",
                columns: new[] { "NiveauId", "Nom", "AnneeScolaire" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Demande_AuteurId",
                table: "Demande",
                column: "AuteurId");

            migrationBuilder.CreateIndex(
                name: "IX_Demande_MatiereId",
                table: "Demande",
                column: "MatiereId");

            migrationBuilder.CreateIndex(
                name: "IX_Demande_Recherche",
                table: "Demande",
                column: "Recherche")
                .Annotation("Npgsql:IndexMethod", "GIN");

            migrationBuilder.CreateIndex(
                name: "IX_Demande_Statut_DateLimite",
                table: "Demande",
                columns: new[] { "Statut", "DateLimite" });

            migrationBuilder.CreateIndex(
                name: "IX_Demande_TypeDocumentId",
                table: "Demande",
                column: "TypeDocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_DemandeClasse_ClasseId",
                table: "DemandeClasse",
                column: "ClasseId");

            migrationBuilder.CreateIndex(
                name: "IX_Evenement_DemandeId_Le",
                table: "Evenement",
                columns: new[] { "DemandeId", "Le" });

            migrationBuilder.CreateIndex(
                name: "IX_Evenement_ParUtilisateurId",
                table: "Evenement",
                column: "ParUtilisateurId");

            migrationBuilder.CreateIndex(
                name: "IX_Fichier_DemandeId",
                table: "Fichier",
                column: "DemandeId");

            migrationBuilder.CreateIndex(
                name: "IX_Fichier_Sha256",
                table: "Fichier",
                column: "Sha256");

            migrationBuilder.CreateIndex(
                name: "IX_Matiere_SectionId_Nom",
                table: "Matiere",
                columns: new[] { "SectionId", "Nom" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Niveau_SectionId_Nom",
                table: "Niveau",
                columns: new[] { "SectionId", "Nom" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Section_Nom",
                table: "Section",
                column: "Nom",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TypeDocument_Nom",
                table: "TypeDocument",
                column: "Nom",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Utilisateur_Telephone",
                table: "Utilisateur",
                column: "Telephone",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Affectation");

            migrationBuilder.DropTable(
                name: "DemandeClasse");

            migrationBuilder.DropTable(
                name: "Evenement");

            migrationBuilder.DropTable(
                name: "Fichier");

            migrationBuilder.DropTable(
                name: "Classe");

            migrationBuilder.DropTable(
                name: "Demande");

            migrationBuilder.DropTable(
                name: "Niveau");

            migrationBuilder.DropTable(
                name: "Matiere");

            migrationBuilder.DropTable(
                name: "TypeDocument");

            migrationBuilder.DropTable(
                name: "Utilisateur");

            migrationBuilder.DropTable(
                name: "Section");
        }
    }
}
