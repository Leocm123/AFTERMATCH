namespace ChestCounter;

/// <summary>
/// The page of the graphical interface: one HTML file (styles and script inside), drawn by the script from the state
/// the counter sends (<see cref="GuiServer"/>). Texts come with the state, in the chosen language.
/// </summary>
public static class GuiPage
{
    /// <summary>Every text of the page, in the chosen language.</summary>
    public static Dictionary<string, string> Texts() => new()
    {
        ["home"] = L.T("Accueil", "Home", "Inicio", "Início"),
        ["report"] = L.T("Coffres", "Chests", "Cofres", "Baús"),
        ["overlay"] = L.T("Overlay", "Overlay", "Overlay", "Overlay"),
        ["settings"] = L.T("Réglages", "Settings", "Ajustes", "Configurações"),
        ["help"] = L.T("Aide", "Help", "Ayuda", "Ajuda"),
        ["navMore"] = L.T("Plus", "More", "Más", "Mais"),
        ["ktAnalysis"] = L.T("Analyse", "Analysis", "Análisis", "Análise"),
        ["bySprite"] = L.T("Par esprit", "By sprite", "Por espíritu", "Por elemental"),
        ["bySpriteSub"] = L.T("les coffres ouverts avec chaque esprit sur toi", "the chests opened with each sprite on you", "los cofres abiertos con cada espíritu encima", "os baús abertos com cada elemental equipado"),
        ["byVehicle"] = L.T("Par véhicule", "By vehicle", "Por vehículo", "Por veículo"),
        ["byVehicleSub"] = L.T("les coffres comptés depuis chaque véhicule", "the chests counted from each vehicle", "los cofres contados desde cada vehículo", "os baús contados de dentro de cada veículo"),
        ["hChestsSeason"] = L.T("Coffres de la saison", "Season chests", "Cofres de la temporada", "Baús na temporada"),
        ["hChestsToday"] = L.T("Coffres aujourd'hui", "Chests today", "Cofres hoy", "Baús hoje"),
        ["hKillsToday"] = L.T("Éliminations aujourd'hui", "Eliminations today", "Eliminaciones hoy", "Abates hoje"),
        ["hWins"] = L.T("Victoires", "Wins", "Victorias", "Vitórias"),
        ["hWinsSub"] = L.T("sur {0} parties · top 10 : {1}", "in {0} matches · top 10: {1}", "en {0} partidas · top 10: {1}", "em {0} partidas · top 10: {1}"),
        ["hLast"] = L.T("Dernière partie", "Last match", "Última partida", "Última partida"),
        ["total"] = L.T("Coffres au total", "Chests in total", "Cofres en total", "Baús no total"),
        ["totalSub"] = L.T("ouverts ou détruits par toi", "opened or destroyed by you", "abiertos o destruidos por ti", "abertos ou destruídos por você"),
        ["byHand"] = L.T("dont {0} ajoutés à la main", "{0} of them added by hand", "de ellos, {0} añadidos a mano", "{0} deles adicionados manualmente"),
        ["session"] = L.T("Session", "Session", "Sesión", "Sessão"),
        ["last"] = L.T("Dernière partie", "Last match", "Última partida", "Última partida"),
        ["squad"] = L.T("Total d'équipe", "Squad total", "Total del equipo", "Total do esquadrão"),
        ["squadWith"] = L.T("avec l'équipe", "with your squad", "con el equipo", "com o esquadrão"),
        ["squadSub"] = L.T("toi + {0} par tes coéquipiers", "you + {0} by your teammates", "tú + {0} de tus compañeros", "você + {0} dos seus colegas de equipe"),
        ["inaccurate"] = L.T("imprécis", "inaccurate", "impreciso", "impreciso"),
        ["inaccurateWhy"] = L.T("Compté dans TES replays : un coffre ouvert par un coéquipier à plus de 150 m de toi n'y est pas, et rien n'est enregistré après ton départ de la partie. Le vrai total de l'équipe est plus haut.",
            "Counted in YOUR replays: a chest a teammate opens more than 150 m away from you is not in them, and nothing is recorded once you leave the match. The real squad total is higher.",
            "Contado en TUS repeticiones: un cofre que un compañero abre a más de 150 m de ti no está en ellas, y no se graba nada después de que salgas de la partida. El total real del equipo es mayor.", "Contado nos SEUS replays: um baú que um colega abre a mais de 150 m de você não aparece neles, e nada é gravado depois que você sai da partida. O total real do esquadrão é maior."),
        ["treasures"] = L.T("Trésors", "Treasures", "Tesoros", "Tesouros"),
        ["matches"] = L.T("parties", "matches", "partidas", "partidas"),
        ["perMatch"] = L.T("{0} par partie", "{0} per match", "{0} por partida", "{0} por partida"),
        ["openReport"] = L.T("Voir les coffres", "See the chests", "Ver los cofres", "Ver baús"),
        ["showOverlay"] = L.T("Afficher l'overlay", "Show the overlay", "Mostrar el overlay", "Mostrar o overlay"),
        ["hideOverlay"] = L.T("Masquer l'overlay", "Hide the overlay", "Ocultar el overlay", "Esconder o overlay"),
        ["lock"] = L.T("Verrouiller l'overlay", "Lock the overlay", "Bloquear el overlay", "Travar o overlay"),
        ["unlock"] = L.T("Déverrouiller pour le déplacer", "Unlock to move it", "Desbloquear para moverlo", "Destravar para mover"),
        ["activity"] = L.T("Activité", "Activity", "Actividad", "Atividade"),
        ["noActivity"] = L.T("Rien pour l'instant.", "Nothing yet.", "Nada por ahora.", "Nada ainda."),
        ["analyzing"] = L.T("Analyse de tes replays…", "Analyzing your replays…", "Analizando tus repeticiones…", "Analisando seus replays…"),
        ["whatsNew"] = L.T("Nouveautés de la {0}", "What's new in {0}", "Novedades de la {0}", "Novidades da {0}"),
        ["newVersion"] = L.T("Nouvelle version {0} disponible", "New version {0} available", "Nueva versión {0} disponible", "Nova versão {0} disponível"),
        ["install"] = L.T("Installer", "Install", "Instalar", "Instalar"),
        ["checkUpdate"] = L.T("Rechercher une mise à jour", "Check for updates", "Buscar actualizaciones", "Procurar atualizações"),
        ["welcome"] = L.T("Bienvenue !", "Welcome!", "¡Bienvenido!", "Bem-vindo!"),
        ["welcomeText"] = L.T("Active d'abord les rediffusions dans Fortnite : Paramètres → Jeu → Rediffusions → Enregistrer les rediffusions. Ensuite, laisse le compteur ouvert : chaque partie est comptée quelques secondes après sa fin. Des coffres ouverts avant ? Le crayon de « Coffres au total » permet de les ajouter.",
            "First turn on replays in Fortnite: Settings → Game → Replays → Record Replays. Then keep the counter open: each match is counted a few seconds after it ends. Chests opened before? The pencil of \"Chests in total\" adds them.",
            "Primero activa las repeticiones en Fortnite: Ajustes → Juego → Repeticiones → Grabar repeticiones. Luego deja el contador abierto: cada partida se cuenta unos segundos después de terminar. ¿Cofres abiertos antes? El lápiz de «Cofres en total» permite añadirlos.", "Primeiro, ative os replays no Fortnite: Configurações → Jogo → Replays → Gravar Replays. Depois, deixe o contador aberto: cada partida é contada alguns segundos depois de terminar. Abriu baús antes? O lápis de \"Baús no total\" adiciona eles."),
        ["ok"] = L.T("OK", "OK", "OK", "OK"),
        ["moreInfo"] = L.T("En savoir plus", "More info", "Más información", "Mais informações"),
        ["wMin"] = L.T("Réduire", "Minimize", "Minimizar", "Minimizar"),
        ["wMax"] = L.T("Agrandir", "Maximize", "Maximizar", "Maximizar"),
        ["wRestore"] = L.T("Niveau inférieur", "Restore down", "Restaurar", "Restaurar"),
        ["wClose"] = L.T("Fermer", "Close", "Cerrar", "Fechar"),
        ["keepOpen"] = L.T("Garder le compteur ouvert", "Keep the counter open", "Mantener el contador abierto", "Manter o contador aberto"),
        ["autoCloseText"] = L.T("Fortnite est fermé : le compteur, ouvert avec Fortnite, va se fermer tout seul.", "Fortnite is closed: the counter, opened with Fortnite, is about to close by itself.", "Fortnite está cerrado: el contador, abierto con Fortnite, se va a cerrar solo.", "O Fortnite foi fechado: o contador, aberto junto com o Fortnite, vai fechar sozinho."),
        ["welcomeQuick"] = L.T("Tes premiers réglages (tu les retrouves à tout moment dans Réglages) :", "Your first settings (you find them at any time in Settings):", "Tus primeros ajustes (los encuentras en cualquier momento en Ajustes):", "Suas primeiras configurações (você encontra elas a qualquer momento em Configurações):"),
        ["welcomeDone"] = L.T("C'est parti !", "Let's go!", "¡Vamos!", "Bora!"),
        ["inGame"] = L.T("Overlay en jeu", "In-game overlay", "Overlay en el juego", "Overlay no jogo"),
        ["inGameHelp"] = L.T("Petite fenêtre toujours au premier plan qui affiche tes coffres en jeu (Fortnite en « Plein écran fenêtré »). Ctrl+Maj+O : afficher / masquer, Ctrl+Maj+L : verrouiller.",
            "Small always-on-top window that shows your chests in game (Fortnite in \"Windowed Fullscreen\"). Ctrl+Shift+O: show / hide, Ctrl+Shift+L: lock.",
            "Pequeña ventana siempre visible que muestra tus cofres en el juego (Fortnite en «Pantalla completa en ventana»). Ctrl+Mayús+O: mostrar / ocultar, Ctrl+Mayús+L: bloquear.", "Janelinha sempre por cima que mostra seus baús no jogo (Fortnite em \"Tela Cheia em Janela\"). Ctrl+Shift+O: mostrar / esconder, Ctrl+Shift+L: travar."),
        ["style"] = L.T("Style", "Style", "Estilo", "Estilo"),
        ["hud"] = L.T("HUD (chiffres avec ombre, sans fond)", "HUD (shadowed figures, no background)", "HUD (cifras con sombra, sin fondo)", "HUD (números com sombra, sem fundo)"),
        ["clean"] = L.T("Épuré (sans fond ni objectifs)", "Clean (no background, no goals)", "Limpio (sin fondo ni metas)", "Limpo (sem fundo nem metas)"),
        ["stacked"] = L.T("Empilé", "Stacked", "Apilado", "Empilhado"),
        ["stackedHelp"] = L.T("Un chiffre par ligne au lieu d'une seule ligne.", "One figure per line instead of a single line.", "Una cifra por línea en vez de una sola línea.", "Um número por linha em vez de uma linha só."),
        ["stack"] = L.T("Épuré empilé (sans fond)", "Clean stacked (no background)", "Limpio apilado (sin fondo)", "Clean empilhado (sem fundo)"),
        ["classic"] = L.T("Panneau (avec fond)", "Panel (with background)", "Panel (con fondo)", "Painel (com fundo)"),
        ["size"] = L.T("Taille", "Size", "Tamaño", "Tamanho"),
        ["opacity"] = L.T("Opacité", "Opacity", "Opacidad", "Opacidade"),
        ["squadToggle"] = L.T("Afficher le total d'équipe", "Show the squad total", "Mostrar el total del equipo", "Mostrar o total do esquadrão"),
        ["squadHelp"] = L.T("Tes coffres + ceux de tous tes coéquipiers (même aléatoires), sur l'overlay et l'accueil.",
            "Your chests + those of all your teammates (random ones too), on the overlay and the home tab.",
            "Tus cofres + los de todos tus compañeros (también los aleatorios), en el overlay y el inicio.", "Seus baús + os de todos os seus colegas (inclusive aleatórios), no overlay e na aba Início."),
        ["obs"] = L.T("Overlay pour OBS (stream)", "Overlay for OBS (stream)", "Overlay para OBS (directo)", "Overlay para o OBS (stream)"),
        ["obsSteps"] = L.T("Dans OBS : Sources → + → Navigateur, coche « Fichier local », choisis ce fichier. Largeur 460, hauteur 300. Pour ne l'avoir que sur le stream, désactive l'overlay en jeu : la page continue d'être mise à jour.",
            "In OBS: Sources → + → Browser, tick \"Local file\", pick this file. Width 460, height 300. To have it on the stream only, turn the in-game overlay off: the page keeps being updated.",
            "En OBS: Fuentes → + → Navegador, marca «Archivo local», elige este archivo. Ancho 460, alto 300. Para tenerlo solo en el directo, desactiva el overlay en el juego: la página se sigue actualizando.", "No OBS: Fontes → + → Navegador, marque \"Arquivo local\" e escolha este arquivo. Largura 460, altura 300. Para ele aparecer só na stream, desligue o overlay no jogo: a página continua sendo atualizada."),
        ["copy"] = L.T("Copier le chemin", "Copy the path", "Copiar la ruta", "Copiar o caminho"),
        ["copied"] = L.T("Copié !", "Copied!", "¡Copiado!", "Copiado!"),
        ["preview"] = L.T("Aperçu", "Preview", "Vista previa", "Prévia"),
        ["language"] = L.T("Langue", "Language", "Idioma", "Idioma"),
        ["times"] = L.T("Heures affichées", "Times shown in", "Horas mostradas en", "Horários mostrados em"),
        ["timesHelp"] = L.T("Dans le rapport et ici : semaines, heures du trésor, parties.", "In the report and here: weeks, Treasure Hours, matches.", "En el informe y aquí: semanas, horas del tesoro, partidas.", "No relatório e aqui: semanas, Horas do Tesouro, partidas."),
        ["timesLocal"] = L.T("Heure locale ({0})", "Local time ({0})", "Hora local ({0})", "Horário local ({0})"),
        ["timesUtc"] = L.T("UTC (heure du jeu)", "UTC (game time)", "UTC (hora del juego)", "UTC (horário do jogo)"),
        ["perf"] = L.T("Mode performance", "Performance mode", "Modo rendimiento", "Modo desempenho"),
        ["perfRecommended"] = L.T("conseillé pour ce PC", "recommended for this PC", "recomendado para este PC", "recomendado para este PC"),
        ["perfHelp"] = L.T("Pour les PC modestes : pas de lecture du replay pendant la partie (les coffres sont comptés à la fin), priorité minimale, fenêtre fermée en mémoire quand elle est réduite, rapport allégé et pas de page OBS.",
            "For low-end PCs: no reading of the replay during the match (the chests are counted at the end), lowest priority, window released from memory when minimized, lean report and no OBS page.",
            "Para PC modestos: sin lectura de la repetición durante la partida (los cofres se cuentan al final), prioridad mínima, ventana liberada de la memoria al minimizarla, informe reducido y sin página de OBS.",
            "Para PCs mais fracos: não lê o replay durante a partida (os baús são contados no final), prioridade mínima, janela liberada da memória ao minimizar, relatório enxuto e sem página do OBS."),
        ["obsPerf"] = L.T("Désactivé en mode performance (Réglages).", "Off in performance mode (Settings).", "Desactivado en modo rendimiento (Ajustes).", "Desligado no modo desempenho (Configurações)."),
        ["goals"] = L.T("Objectifs", "Goals", "Metas", "Metas"),
        ["goalsHelp"] = L.T("Affichés sur l'overlay et dans l'app. 0 = pas d'objectif.", "Shown on the overlay and in the app. 0 = no goal.", "Se muestran en el overlay y en la app. 0 = sin meta.", "Aparecem no overlay e no app. 0 = sem meta."),
        ["perDay"] = L.T("Par jour", "Per day", "Por día", "Por dia"),
        ["perWeek"] = L.T("Par semaine", "Per week", "Por semana", "Por semana"),
        ["perDayFallback"] = L.T("Par jour (sans historique)", "Per day (without history)", "Por día (sin historial)", "Por dia (sem histórico)"),
        ["perWeekFallback"] = L.T("Par semaine (sans historique)", "Per week (without history)", "Por semana (sin historial)", "Por semana (sem histórico)"),
        ["fromMonday"] = L.T("Depuis lundi.", "From Monday.", "Desde el lunes.", "A partir de segunda."),
        ["goalsLive"] = L.T("Pendant le live", "During the live", "Durante el directo", "Durante a live"),
        ["autoGoals"] = L.T("Objectifs automatiques", "Automatic goals", "Metas automáticas", "Meta automática"),
        ["autoGoalsHelp"] = L.T("Le compteur fixe les objectifs d'après tes 14 derniers jours et 4 dernières semaines (+10 %).",
            "The counter sets the goals from your last 14 days and 4 weeks (+10%).",
            "El contador fija las metas según tus últimos 14 días y 4 semanas (+10 %).",
            "O contador define as metas pelos seus últimos 14 dias e 4 semanas (+10%)."),
        ["autoGoalsNow"] = L.T("En ce moment : {0} par jour · {1} par semaine", "Right now: {0} a day · {1} a week", "Ahora: {0} por día · {1} por semana", "Agora: {0} por dia · {1} por semana"),
        ["autoGoalsNone"] = L.T("Pas encore d'historique : les nombres ci-dessous sont utilisés.", "No history yet: the numbers below are used.", "Aún no hay historial: se usan los números de abajo.", "Ainda sem histórico: os números abaixo são usados."),
        ["missions"] = L.T("Missions de la semaine", "Weekly missions", "Misiones de la semana", "Missões da semana"),
        ["dailyMissions"] = L.T("Missions du jour", "Today's missions", "Misiones del día", "Missões do dia"),
        ["dailyMissionsHelp"] = L.T("{0}/{1} accomplies · nouvelles demain", "{0}/{1} done · new ones tomorrow", "{0}/{1} cumplidas · nuevas mañana", "{0}/{1} concluídas · novas amanhã"),
        ["missionsHelp"] = L.T("{0}/{1} accomplies · nouvelles lundi", "{0}/{1} done · new ones on Monday", "{0}/{1} cumplidas · nuevas el lunes", "{0}/{1} concluídas · novas na segunda"),
        ["achievements"] = L.T("Succès", "Achievements", "Logros", "Conquistas"),
        ["perfOn"] = L.T("Activer le mode performance", "Turn on performance mode", "Activar el modo rendimiento", "Ativar o modo desempenho"),
        ["showInGame"] = L.T("Afficher en jeu", "Show in game", "Mostrar en el juego", "Mostrar no jogo"),
        ["overlayCardHelp"] = L.T("Petite fenêtre toujours au premier plan avec tes coffres (Fortnite en « Plein écran fenêtré »).", "Small always-on-top window with your chests (Fortnite in \"Windowed Fullscreen\").", "Pequeña ventana siempre visible con tus cofres (Fortnite en «Pantalla completa en ventana»).", "Janelinha sempre por cima com seus baús (Fortnite em \"Tela Cheia em Janela\")."),
        ["uninstallKeep"] = L.T("Désinstaller et garder mon historique", "Uninstall, keep my history", "Desinstalar y conservar mi historial", "Desinstalar e manter meu histórico"),
        ["uninstallAll"] = L.T("Désinstaller et tout supprimer", "Uninstall and delete everything", "Desinstalar y borrarlo todo", "Desinstalar e apagar tudo"),
        ["todayTile"] = L.T("Aujourd'hui", "Today", "Hoy", "Hoje"),
        ["sessionOver"] = L.T("Session terminée", "Session over", "Sesión terminada", "Sessão encerrada"),
        ["sessionMinutes"] = L.T("{0} min de jeu", "{0} min of play", "{0} min de juego", "{0} min de jogo"),
        ["chestsCap"] = L.T("coffres", "chests", "cofres", "baús"),
        ["bestCap"] = L.T("meilleure partie", "best match", "mejor partida", "melhor partida"),
        ["placeCap"] = L.T("classement moyen", "average placement", "puesto medio", "colocação média"),
        ["stormCap"] = L.T("dans la tempête", "in the storm", "en la tormenta", "na tempestade"),
        ["newRecords"] = L.T("Nouveaux records :", "New records:", "Nuevos récords:", "Novos recordes:"),
        ["notifs"] = L.T("Notifications Windows", "Windows notifications", "Notificaciones de Windows", "Notificações do Windows"),
        ["notifsHelp"] = L.T("Record, trésor, objectif atteint, succès et fin de session.", "Record, treasure, goal reached, achievement and end of session.", "Récord, tesoro, meta cumplida, logro y fin de sesión.", "Recorde, tesouro, meta batida, conquista e fim de sessão."),
        ["mapAllMatches"] = L.T("Toutes les parties", "All matches", "Todas las partidas", "Todas as partidas"),
        ["mapRoute"] = L.T("Parcours de la partie", "Match route", "Ruta de la partida", "Rota da partida"),
        ["recap"] = L.T("Rétrospective", "Recap", "Resumen", "Retrospectiva"),
        ["recapSave"] = L.T("Enregistrer l'image", "Save the picture", "Guardar la imagen", "Salvar imagem"),
        ["recapCopy"] = L.T("Copier l'image", "Copy the picture", "Copiar la imagen", "Copiar imagem"),
        ["rcTitle"] = L.T("Ma saison", "My season", "Mi temporada", "Minha temporada"),
        ["rcChests"] = L.T("coffres ouverts", "chests opened", "cofres abiertos", "baús abertos"),
        ["rcBestDay"] = L.T("meilleur jour", "best day", "mejor día", "melhor dia"),
        ["rcWins"] = L.T("Top 1", "Victory Royales", "Victorias", "Vitórias"),
        ["rcLanding"] = L.T("Atterrissage préféré", "Favourite landing", "Aterrizaje favorito", "Pouso favorito"),
        ["rcSprite"] = L.T("Esprit préféré", "Favourite sprite", "Espíritu favorito", "Elemental favorito"),
        ["rcSeason"] = L.T("Saison", "Season", "Temporada", "Temporada"),
        ["rcSeasonTitle"] = L.T("Ma saison", "My season", "Mi temporada", "Minha temporada"),
        ["rcWeapon"] = L.T("Arme la plus trouvée", "Most found weapon", "Arma más encontrada", "Arma mais encontrada"),
        ["rcStreak"] = L.T("Plus longue série (jours)", "Longest streak (days)", "Racha más larga (días)", "Maior sequência (dias)"),
        ["grpLook"] =L.T("Apparence", "Look", "Apariencia", "Aparência"),
        ["grpPerfHelp"] = L.T("Pour que le jeu garde toute la puissance du PC.", "So that the game keeps all the power of the PC.", "Para que el juego conserve toda la potencia del PC.", "Para o jogo ficar com toda a força do PC."),
        ["grpWindow"] = L.T("Fenêtre", "Window", "Ventana", "Janela"),
        ["grpWindowHelp"] = L.T("Où elle va quand tu la réduis, et les notifications.", "Where it goes when minimized, and the notifications.", "Adónde va al minimizarla y las notificaciones.", "Para onde ela vai ao minimizar e os avisos."),
        ["grpStart"] = L.T("Démarrage et mises à jour", "Startup and updates", "Inicio y actualizaciones", "Inicialização e atualizações"),
        ["grpStartHelp"] = L.T("Comment le compteur s'ouvre et se met à jour.", "How the counter opens and updates.", "Cómo se abre y se actualiza el contador.", "Como o contador abre e se atualiza."),
        ["grpReplays"] = L.T("Replays et compte", "Replays and account", "Repeticiones y cuenta", "Replays e conta"),
        ["grpReplaysHelp"] = L.T("Où Fortnite enregistre tes parties.", "Where Fortnite saves your matches.", "Dónde guarda Fortnite tus partidas.", "Onde o Fortnite salva suas partidas."),
        ["shortcuts"] = L.T("Raccourcis", "Shortcuts", "Atajos", "Atalhos"),
        ["shortcutsHelp"] = L.T("Fonctionnent partout, même en jeu.", "Work anywhere, even in game.", "Funcionan en cualquier lugar, incluso en el juego.", "Funcionam em qualquer lugar, até dentro do jogo."),
        ["scShow"] = L.T("Afficher / masquer l'overlay", "Show / hide the overlay", "Mostrar / ocultar el overlay", "Mostrar / esconder o overlay"),
        ["scLock"] = L.T("Verrouiller / déverrouiller (déverrouillé : glisse pour le déplacer)", "Lock / unlock (unlocked: drag to move it)", "Bloquear / desbloquear (desbloqueado: arrástralo para moverlo)", "Travar / destravar (destravado: arraste para mover)"),
        ["previewHelp"] = L.T("Le même affichage que la page pour OBS, mise à jour en direct.", "The same look as the page for OBS, updated live.", "El mismo aspecto que la página para OBS, actualizado en directo.", "O mesmo visual da página do OBS, atualizado ao vivo."),
        ["howTitle"] = L.T("Comment ça marche", "How it works", "Cómo funciona", "Como funciona"),
        ["dataTitle"] = L.T("Tes données", "Your data", "Tus datos", "Seus dados"),
        ["dataHelp"] = L.T("Historique, réglages, rapport et journal d'erreurs, sur ce PC.", "History, settings, report and error log, on this PC.", "Historial, ajustes, informe y registro de errores, en este PC.", "Histórico, configurações, relatório e log de erros, neste PC."),
        ["supportTitle"] = L.T("Besoin d'aide ?", "Need help?", "¿Necesitas ayuda?", "Precisa de ajuda?"),
        ["supportHelp"] = L.T("Un replay illisible ou un compte faux : signale-le avec le journal d'erreurs.", "An unreadable replay or a wrong count: report it with the error log.", "Una repetición ilegible o una cuenta errónea: infórmalo con el registro de errores.", "Um replay ilegível ou uma contagem errada: informe com o log de erros."),
        ["uninstallHelp"] = L.T("Ferme AFTERMATCH et supprime son fichier .exe.", "Closes AFTERMATCH and deletes its .exe file.", "Cierra AFTERMATCH y borra su archivo .exe.", "Fecha o AFTERMATCH e apaga o arquivo .exe dele."),
        ["mapAll"] = L.T("Tout", "All", "Todo", "Tudo"),
        ["mapWeek"] = L.T("Cette semaine", "This week", "Esta semana", "Esta semana"),
        ["mapLast"] = L.T("Dernière partie", "Last match", "Última partida", "Última partida"),
        ["mapPoints"] = L.T("Points", "Points", "Puntos", "Pontos"),
        ["mapHeat"] = L.T("Chaleur", "Heat", "Calor", "Calor"),
        ["mapZoomIn"] = L.T("Zoomer", "Zoom in", "Acercar", "Aproximar"),
        ["mapZoomOut"] = L.T("Dézoomer", "Zoom out", "Alejar", "Afastar"),
        ["mapReset"] = L.T("Recentrer", "Reset the view", "Recentrar", "Recentralizar"),
        ["mapHint"] = L.T("Molette : zoom · glisser : déplacer · double clic : zoomer", "Wheel: zoom · drag: move · double click: zoom in", "Rueda: zoom · arrastrar: mover · doble clic: acercar", "Roda do mouse: zoom · arrastar: mover · clique duplo: aproximar"),
        ["mapLegend"] = L.T("Types de coffre", "Chest types", "Tipos de cofre", "Tipos de baú"),
        ["mapWhere"] = L.T("Là où tu en ouvres le plus", "Where you open the most", "Donde más abres", "Onde você mais abre"),
        ["mapEmpty"] = L.T("La carte se remplit avec les parties analysées à partir de la version 1.8.", "The map fills up with the matches analyzed from version 1.8 on.", "El mapa se llena con las partidas analizadas desde la versión 1.8.", "O mapa é preenchido com as partidas analisadas a partir da versão 1.8."),
        ["mapStorm"] = L.T("Dans la tempête", "In the storm", "En la tormenta", "Na tempestade"),
        ["mapSource"] = L.T("Carte", "Map", "Mapa", "Mapa"),
        ["brand"] = "AFTERMATCH",
        ["map"] = L.T("Carte", "Map", "Mapa", "Mapa"),
        ["tlTitle"] = L.T("Chronologie de la partie", "Match timeline", "Cronología de la partida", "Linha do tempo da partida"),
        ["tlChest"] = L.T("Coffre ouvert", "Chest opened", "Cofre abierto", "Baú aberto"),
        ["tlDestroyed"] = L.T("détruit", "destroyed", "destruido", "destruído"),
        ["tlElim"] = L.T("Élimination", "Elimination", "Eliminación", "Eliminação"),
        ["tlKnock"] = L.T("Mis à terre", "Knock", "Derribo", "Derrubada"),
        ["tlDowned"] = L.T("Tu es à terre", "You were knocked", "Te derribaron", "Você foi derrubado"),
        ["tlDeath"] = L.T("Éliminé", "Eliminated", "Eliminado", "Você foi eliminado"),
        ["sprites"] = L.T("Esprits", "Sprites", "Espíritus", "Elementais"),
        ["spLoading"] = L.T("Chargement…", "Loading…", "Cargando…", "Carregando…"),
        ["spEmptyT"] = L.T("Aucun esprit pour l'instant", "No sprites yet", "Aún no hay espíritus", "Nenhum elemental ainda"),
        ["spEmpty"] = L.T("Joue une partie avec un esprit équipé : chaque coffre sera associé à l'esprit que tu portais à ce moment-là.",
            "Play a match with a sprite equipped: each chest is tied to the sprite you carried at that moment.",
            "Juega una partida con un espíritu equipado: cada cofre se asocia al espíritu que llevabas en ese momento.",
            "Jogue uma partida com um elemental equipado: cada baú fica ligado ao elemental que você carregava naquele momento."),
        ["spOld"] = L.T("Tes parties ont été analysées avant cette version : les replays encore sur le PC sont analysés de nouveau, les plus anciens n'ont pas cette info.",
            "Your matches were analyzed before this version: replays still on your PC are analyzed again, older ones do not have this.",
            "Tus partidas se analizaron antes de esta versión: los replays que siguen en el PC se analizan de nuevo, los más antiguos no tienen este dato.",
            "Suas partidas foram analisadas antes desta versão: os replays que ainda estão no PC são analisados de novo, os mais antigos não têm essa informação."),
        ["spIntro"] = L.T("{0} coffres dans {1} parties, selon l'esprit porté à l'ouverture. Changer d'esprit en pleine partie est pris en compte.",
            "{0} chests in {1} matches, by the sprite carried when each was opened. Switching sprites mid-match is taken into account.",
            "{0} cofres en {1} partidas, según el espíritu que llevabas al abrir cada uno. Cambiar de espíritu en plena partida se tiene en cuenta.",
            "{0} baús em {1} partidas, pelo elemental que você carregava ao abrir cada um. Trocar de elemental no meio da partida é levado em conta."),
        ["spSkipped"] = L.T("{0} parties plus anciennes sans cette info.", "{0} older matches without this.", "{0} partidas más antiguas sin este dato.", "{0} partidas mais antigas sem essa informação."),
        ["spChests"] = L.T("coffres", "chests", "cofres", "baús"),
        ["spOpened"] = L.T("ouverts", "opened", "abiertos", "abertos"),
        ["spDestroyed"] = L.T("détruits", "destroyed", "destruidos", "destruídos"),
        ["spTreasures"] = L.T("trésors", "treasures", "tesoros", "tesouros"),
        ["spPerMin"] = L.T("par minute", "per minute", "por minuto", "por minuto"),
        ["spCarried1"] = L.T("Porté dans {0} partie · {1} min", "Carried in {0} match · {1} min", "Llevado en {0} partida · {1} min", "Usado em {0} partida · {1} min"),
        ["spCarried"] = L.T("Porté dans {0} parties · {1} min", "Carried in {0} matches · {1} min", "Llevado en {0} partidas · {1} min", "Usado em {0} partidas · {1} min"),
        ["kills"] = L.T("Éliminations", "Eliminations", "Eliminaciones", "Abates"),
        ["ovContent"] = L.T("Ce qu'il compte", "What it counts", "Qué cuenta", "O que ele conta"),
        ["ovContentHelp"] = L.T("Les éliminations : total, partie en cours, dernière partie, session et record. Les deux : les coffres, avec les éliminations de la session.",
            "Eliminations: total, current match, last match, session and best. Both: the chests, with the session's eliminations.",
            "Eliminaciones: total, partida actual, última partida, sesión y récord. Ambos: los cofres, con las eliminaciones de la sesión.",
            "Abates: total, partida atual, última partida, sessão e recorde. Os dois: os baús, com os abates da sessão."),
        ["ovChests"] = L.T("Coffres", "Chests", "Cofres", "Baús"),
        ["ovBoth"] = L.T("Coffres + éliminations", "Chests + eliminations", "Cofres + eliminaciones", "Baús + abates"),
        ["mapWhereKills"] = L.T("Où tu élimines le plus", "Where you eliminate the most", "Dónde eliminas más", "Onde você mais elimina"),
        ["mapChests"] = L.T("Coffres", "Chests", "Cofres", "Baús"),
        ["kiEmptyT"] = L.T("Aucune élimination pour l'instant", "No eliminations yet", "Aún no hay eliminaciones", "Nenhum abate ainda"),
        ["kiEmpty"] = L.T("Tes éliminations apparaissent ici après ta prochaine partie.", "Your eliminations show up here after your next match.", "Tus eliminaciones aparecen aquí después de tu próxima partida.", "Seus abates aparecem aqui depois da próxima partida."),
        ["kiIntro"] = L.T("{0} éliminations en {1} parties.", "{0} eliminations in {1} matches.", "{0} eliminaciones en {1} partidas.", "{0} abates em {1} partidas."),
        ["kiDetailed"] = L.T("Distance, bots, esprits et véhicules : les {0} parties analysées depuis la version 1.17 (les replays encore sur le PC sont analysés de nouveau).",
            "Distance, bots, sprites and vehicles: the {0} matches analyzed since version 1.17 (replays still on your PC are analyzed again).",
            "Distancia, bots, espíritus y vehículos: las {0} partidas analizadas desde la versión 1.17 (los replays que siguen en el PC se analizan de nuevo).",
            "Distância, bots, elementais e veículos: as {0} partidas analisadas a partir da versão 1.17 (os replays que ainda estão no PC são analisados de novo)."),
        ["kiTotal"] = L.T("Éliminations", "Eliminations", "Eliminaciones", "Abates"),
        ["kiAvg"] = L.T("Par partie", "Per match", "Por partida", "Por partida"),
        ["kiKd"] = L.T("K/D", "K/D", "K/D", "K/D"),
        ["kiKdSub"] = L.T("{0} morts", "{0} deaths", "{0} muertes", "{0} mortes"),
        ["kiPerMin"] = L.T("Par minute en vie", "Per minute alive", "Por minuto vivo", "Por minuto vivo"),
        ["kiKnocks"] = L.T("Mis à terre", "Knocks", "Derribos", "Derrubadas"),
        ["kiNoKill"] = L.T("Parties sans élimination", "Matches with no elimination", "Partidas sin eliminación", "Partidas sem abate"),
        ["kiBest"] = L.T("Record en une partie", "Best match", "Récord en una partida", "Recorde numa partida"),
        ["kiLongest"] = L.T("Élimination la plus lointaine", "Longest elimination", "Eliminación más lejana", "Abate mais longo"),
        ["kiFirst"] = L.T("Première élimination, en moyenne", "First elimination, on average", "Primera eliminación, de media", "Primeiro abate, em média"),
        ["kiFirstSub"] = L.T("après le début du replay", "into the replay", "desde el inicio del replay", "depois do início do replay"),
        ["kiDistance"] = L.T("Distance", "Distance", "Distancia", "Distância"),
        ["kiDistSub"] = L.T("{0} éliminations où les deux joueurs sont dans le replay", "{0} eliminations with both players in the replay", "{0} eliminaciones con los dos jugadores en el replay", "{0} abates com os dois jogadores no replay"),
        ["kiWho"] = L.T("Bots ou joueurs", "Bots or players", "Bots o jugadores", "Bots ou jogadores"),
        ["kiBots"] = L.T("Bots", "Bots", "Bots", "Bots"),
        ["kiPeople"] = L.T("Joueurs", "Players", "Jugadores", "Jogadores"),
        ["kiModes"] = L.T("Par mode", "By mode", "Por modo", "Por modo"),
        ["kiPlaces"] = L.T("Par classement", "By placement", "Por puesto", "Por colocação"),
        ["kiAvgShort"] = L.T("moy. par partie", "avg. per match", "media por partida", "média por partida"),
        ["kiWeeks"] = L.T("8 dernières semaines", "Last 8 weeks", "Últimas 8 semanas", "Últimas 8 semanas"),
        ["kiSprites"] = L.T("Par esprit porté", "By sprite carried", "Por espíritu llevado", "Por elemental carregado"),
        ["kiChests"] = L.T("Coffres et éliminations", "Chests and eliminations", "Cofres y eliminaciones", "Baús e abates"),
        ["kiChestsSub"] = L.T("éliminations moyennes selon les coffres ouverts dans la partie", "average eliminations by chests opened in the match", "eliminaciones medias según los cofres abiertos en la partida", "média de abates pelos baús abertos na partida"),
        ["kiBefore"] = L.T("Avant ton premier coffre", "Before your first chest", "Antes de tu primer cofre", "Antes do seu primeiro baú"),
        ["kiAfter"] = L.T("Après", "After it", "Después", "Depois dele"),
        ["kiVehicles"] = L.T("Depuis un véhicule", "From a vehicle", "Desde un vehículo", "De dentro de um veículo"),
        ["kiNoVehicle"] = L.T("Aucune pour l'instant.", "None yet.", "Ninguna por ahora.", "Nenhum ainda."),
        ["ktSummary"] = L.T("Résumé", "Summary", "Resumen", "Resumo"),
        ["ktLive"] = L.T("Live", "Live", "Directo", "Live"),
        ["ktSquad"] = L.T("Équipe", "Squad", "Equipo", "Esquadrão"),
        ["ktMatches"] = L.T("Parties", "Matches", "Partidas", "Partidas"),
        ["ktToday"] = L.T("Aujourd'hui", "Today", "Hoy", "Hoje"),
        ["ktTodayLow"] = L.T("aujourd'hui", "today", "hoy", "hoje"),
        ["ktWeek"] = L.T("Cette semaine", "This week", "Esta semana", "Esta semana"),
        ["ktLastWeek"] = L.T("semaine passée : {0}", "last week: {0}", "semana pasada: {0}", "semana passada: {0}"),
        ["ktStreak"] = L.T("Série de parties avec élim.", "Matches in a row with an elim", "Partidas seguidas con elim.", "Partidas seguidas com abate"),
        ["ktStreakBest"] = L.T("record : {0}", "best: {0}", "récord: {0}", "recorde: {0}"),
        ["ktBestDay"] = L.T("Meilleur jour", "Best day", "Mejor día", "Melhor dia"),
        ["ktPerDay"] = L.T("Éliminations par jour", "Eliminations per day", "Eliminaciones por día", "Abates por dia"),
        ["ktGoals"] = L.T("Objectifs d'éliminations", "Eliminations goals", "Metas de eliminaciones", "Metas de abates"),
        ["ktDate"] = L.T("Date", "Date", "Fecha", "Data"),
        ["ktMode"] = L.T("Mode", "Mode", "Modo", "Modo"),
        ["ktPlace"] = L.T("Place", "Placement", "Puesto", "Colocação"),
        ["ktLongestShort"] = L.T("Plus loin", "Longest", "Más lejos", "Mais longo"),
        ["ktOnMap"] = L.T("Voir cette partie sur la carte", "See this match on the map", "Ver esta partida en el mapa", "Ver esta partida no mapa"),
        ["kgLive"] = L.T("Tes éliminations", "Your eliminations", "Tus eliminaciones", "Seus abates"),
        ["kgLiveHelp"] = L.T("Comptées depuis « Lancer le live » (onglet Éliminations).", "Counted from \"Start the live\" (Eliminations tab).", "Contadas desde «Iniciar directo» (pestaña Eliminaciones).", "Contados desde \"Começar live\" (aba Abates)."),
        ["kgSquad"] = L.T("Éliminations de l'équipe", "Squad eliminations", "Eliminaciones del equipo", "Abates do squad"),
        ["kgSquadHelp"] = L.T("Les tiennes et celles de tes coéquipiers, toutes parties du live.", "Yours and your teammates', every match of the live.", "Las tuyas y las de tus compañeros, todas las partidas del directo.", "Os seus e os dos seus colegas, em todas as partidas da live."),
        ["lvHideMe"] = L.T("Me cacher sur la page OBS", "Hide me on the OBS page", "Ocultarme en la página de OBS", "Esconder meu nome na página do OBS"),
        ["lvHideMeHelp"] = L.T("Les viewers ne voient que leur classement et le total de l'équipe : pas ta ligne, pas tes éliminations, le MVP entre eux. Pour que personne ne se compare à toi.",
            "Viewers only see their own ranking and the squad's total: not your row, not your eliminations, the MVP among them. So that nobody compares themselves with you.",
            "Los espectadores solo ven su clasificación y el total del equipo: ni tu fila ni tus eliminaciones, el MVP entre ellos. Para que nadie se compare contigo.",
            "Quem assiste vê só o ranking deles e o total do squad: sem a sua linha, sem os seus abates, e o MVP entre eles. Para ninguém se comparar com você."),
        ["lvHidden"] = L.T("caché sur OBS", "hidden on OBS", "oculto en OBS", "oculto no OBS"),
        ["lvTitle"] = L.T("Mode live", "Live mode", "Modo directo", "Modo live"),
        ["lvHelp"] = L.T("Pour jouer avec tes viewers : à partir du lancement, le compteur suit tes éliminations, celles de l'équipe et le classement de tous ceux qui jouent avec toi, aussi sur une page pour OBS.",
            "To play with your viewers: from the start, the counter follows your eliminations, the squad's and the ranking of everybody who plays with you, also on a page for OBS.",
            "Para jugar con tus espectadores: desde el inicio, el contador sigue tus eliminaciones, las del equipo y la clasificación de todos los que juegan contigo, también en una página para OBS.",
            "Para jogar com quem assiste: a partir do início, o contador acompanha os seus abates, os do squad e o ranking de todo mundo que joga com você, também numa página para o OBS."),
        ["lvStart"] = L.T("Lancer le live", "Start the live", "Iniciar directo", "Começar live"),
        ["lvStop"] = L.T("Terminer le live", "End the live", "Terminar directo", "Encerrar live"),
        ["lvSince"] = L.T("En cours depuis {0} · {1} parties", "Going on since {0} · {1} matches", "En curso desde las {0} · {1} partidas", "Rolando desde {0} · {1} partidas"),
        ["lvSquad"] = L.T("Éliminations de l'équipe", "Squad eliminations", "Eliminaciones del equipo", "Abates do squad"),
        ["lvMine"] = L.T("Les tiennes", "Yours", "Tuyas", "Seus"),
        ["lvMvp"] = L.T("MVP de la dernière partie", "MVP of the last match", "MVP de la última partida", "MVP da última partida"),
        ["lvRank"] = L.T("Classement du live", "Live ranking", "Clasificación del directo", "Ranking da live"),
        ["lvEmpty"] = L.T("Personne pour l'instant : le classement se remplit à la fin de chaque partie.", "Nobody yet: the ranking fills in at the end of each match.", "Nadie por ahora: la clasificación se llena al final de cada partida.", "Ninguém ainda: o ranking enche ao fim de cada partida."),
        ["lvObs"] = L.T("Page pour OBS", "Page for OBS", "Página para OBS", "Página para o OBS"),
        ["lvObsHelp"] = L.T("Source « Navigateur » d'OBS, fichier local : copie le chemin et colle-le.", "An OBS \"Browser\" source, local file: copy the path and paste it.", "Fuente «Navegador» de OBS, archivo local: copia la ruta y pégala.", "Fonte \"Navegador\" do OBS, arquivo local: copie o caminho e cole."),
        ["lvCopy"] = L.T("Copier le chemin", "Copy the path", "Copiar la ruta", "Copiar o caminho"),
        ["kiGameT"] = L.T("Éliminations de la saison", "Season eliminations", "Eliminaciones de la temporada", "Abates da temporada"),
        ["kiGameSub"] = L.T("selon l'onglet Carrière · {0} comptées dans tes replays", "from the Career tab · {0} counted in your replays", "según la pestaña Carrera · {0} contadas en tus replays", "pela aba Carreira · {0} contados nos seus replays"),
        ["kiGameEdit"] = L.T("Éliminations de la saison (onglet Carrière)", "Season eliminations (Career tab)", "Eliminaciones de la temporada (pestaña Carrera)", "Abates da temporada (aba Carreira)"),
        ["kiGameHelp"] = L.T("Tape le total d'éliminations de la saison affiché dans l'onglet Carrière de Fortnite. Le compteur y ajoute ensuite chaque partie qu'il compte, jusqu'à la saison suivante. Les moyennes, le K/D et le reste continuent d'utiliser seulement tes replays.",
            "Type the season eliminations shown in Fortnite's Career tab. The counter then adds each match it counts, until the next season. Averages, K/D and the rest keep using your replays only.",
            "Escribe el total de eliminaciones de la temporada que muestra la pestaña Carrera de Fortnite. El contador le suma después cada partida que cuenta, hasta la próxima temporada. Las medias, el K/D y lo demás siguen usando solo tus replays.",
            "Digite o total de abates da temporada que aparece na aba Carreira do Fortnite. O contador soma a ele cada partida que contar depois, até a próxima temporada. Médias, K/D e o resto continuam usando só os seus replays."),
        ["kiGameRemove"] = L.T("Retirer", "Remove", "Quitar", "Remover"),
        ["kiGameWhen"] = L.T("Saisi le {0}.", "Typed on {0}.", "Introducido el {0}.", "Informado em {0}."),
        ["kiInMatches"] = L.T("en {0} parties", "in {0} matches", "en {0} partidas", "em {0} partidas"),
        ["kiSpritesSub"] = L.T("éliminations selon l'esprit porté à ce moment-là", "eliminations by the sprite carried at that moment", "eliminaciones según el espíritu llevado en ese momento", "abates pelo elemental que você carregava no momento"),
        ["kiRank"] = L.T("Classement de l'équipe", "Squad ranking", "Clasificación del equipo", "Ranking do esquadrão"),
        ["kiRankSub"] = L.T("éliminations des parties jouées ensemble", "eliminations in the matches played together", "eliminaciones de las partidas jugadas juntos", "abates das partidas jogadas junto"),
        ["kiRankEmpty"] = L.T("Aucune partie en équipe sur cette période (depuis la version 1.17).", "No squad match in this period (since version 1.17).", "Ninguna partida en equipo en este periodo (desde la versión 1.17).", "Nenhuma partida em equipe neste período (a partir da versão 1.17)."),
        ["kiRankPlayer"] = L.T("Joueur", "Player", "Jugador", "Jogador"),
        ["kiRankBest"] = L.T("Meilleure partie", "Best match", "Mejor partida", "Melhor partida"),
        ["kiRankTogether"] = L.T("Parties ensemble", "Matches together", "Partidas juntos", "Partidas juntos"),
        ["kiYou"] = L.T("toi", "you", "tú", "você"),
        ["kiMonth"] = L.T("Ce mois", "This month", "Este mes", "Este mês"),
        ["kiMore"] = L.T("Plus de détails", "More details", "Más detalles", "Mais detalhes"),
        ["kiMore5"] = L.T("Afficher plus", "Show more", "Mostrar más", "Mostrar mais"),
        ["kiFirstChest"] = L.T("Ton premier coffre", "Your first chest", "Tu primer cofre", "Seu primeiro baú"),
        ["kiOf"] = L.T("{0} sur {1} éliminations", "{0} of {1} eliminations", "{0} de {1} eliminaciones", "{0} de {1} abates"),
        ["kiChestsN"] = L.T("{0} coffres", "{0} chests", "{0} cofres", "{0} baús"),
        ["vehicles"] = L.T("Véhicules", "Vehicles", "Vehículos", "Veículos"),
        // Seasons (1.25): the selector, the banner of an older season, the Seasons tab.
        ["seasons"] = L.T("Saisons", "Seasons", "Temporadas", "Temporadas"),
        ["season"] = L.T("Saison", "Season", "Temporada", "Temporada"),
        ["seasonNow"] = L.T("actuelle", "current", "actual", "atual"),
        ["seasonViewing"] = L.T("Tu regardes : {0}", "Viewing: {0}", "Viendo: {0}", "Vendo: {0}"),
        ["seasonViewingSub"] = L.T("Les chiffres, le rapport et la carte montrent cette période. L'overlay, le live, les objectifs et les missions restent sur la saison actuelle.",
            "The figures, the report and the map show this period. The overlay, the live mode, the goals and the missions stay on the current season.",
            "Las cifras, el informe y el mapa muestran este período. El overlay, el modo directo, los objetivos y las misiones siguen en la temporada actual.",
            "Os números, o relatório e o mapa mostram esse período. O overlay, o modo live, as metas e as missões continuam na temporada atual."),
        ["seasonBack"] = L.T("Revenir à la saison actuelle", "Back to the current season", "Volver a la temporada actual", "Voltar para a temporada atual"),
        ["snIntro"] = L.T("Chaque saison à part, rien n'est effacé. Clique sur une saison pour voir toute l'appli sur elle.",
            "Each season on its own, nothing is deleted. Click a season to see the whole app for it.",
            "Cada temporada por separado, no se borra nada. Haz clic en una temporada para ver toda la app en ella.",
            "Cada temporada separada, nada é apagado. Clique numa temporada para ver o app inteiro nela."),
        ["snViewing"] = L.T("affichée", "shown", "mostrada", "em exibição"),
        ["snSee"] = L.T("Voir cette saison", "See this season", "Ver esta temporada", "Ver esta temporada"),
        ["snSeeAll"] = L.T("Voir toutes les saisons ensemble", "See all seasons together", "Ver todas las temporadas juntas", "Ver todas as temporadas juntas"),
        ["snWins"] = L.T("victoires", "wins", "victorias", "vitórias"),
        ["snKillsPer"] = L.T("élim. / partie", "elims / match", "elim. / partida", "abates / partida"),
        ["snBestKills"] = L.T("record d'élim.", "best elims", "récord de elim.", "recorde de abates"),
        ["snChestsPer"] = L.T("coffres / partie", "chests / match", "cofres / partida", "baús / partida"),
        ["snBestChests"] = L.T("record de coffres", "best chests", "récord de cofres", "recorde de baús"),
        ["snSprite"] = L.T("esprit préféré", "top sprite", "espíritu favorito", "elemental favorito"),
        ["snGame"] = L.T("onglet Carrière", "Career tab", "pestaña Carrera", "aba Carreira"),
        ["snEmpty"] = L.T("Aucune partie cette saison pour l'instant.", "No match this season yet.", "Ninguna partida esta temporada todavía.", "Nenhuma partida nesta temporada ainda."),
        // ---- Fortnite Infinite: the Infinite tab (runs, wins in a row, the "Eliminate Infinites" track).
        ["infinite"] = L.T("Infini", "Infinite", "Infinito", "Infinito"),
        ["infIntro"] = L.T("Gagne une partie pour devenir Infini : tu tombes dans la suivante déjà commencée, avec le même équipement. Chaque victoire d'affilée monte le niveau de la série ; être éliminé y met fin.",
            "Win a match to become an Infinite: you drop into the next one already going, with the same loadout. Each win in a row raises the run's level; being eliminated ends it.",
            "Gana una partida para volverte Infinito: caes en la siguiente ya empezada, con el mismo equipo. Cada victoria seguida sube el nivel de la racha; ser eliminado la termina.",
            "Vença uma partida para virar Infinito: você cai na próxima já em andamento, com o mesmo equipamento. Cada vitória seguida sobe o nível da jornada; ser eliminado a encerra."),
        ["infLevel"] = L.T("Série en cours", "Current run", "Racha actual", "Jornada atual"),
        ["infLevelOn"] = L.T("victoires d'affilée · depuis {0}", "wins in a row · since {0}", "victorias seguidas · desde {0}", "vitórias seguidas · desde {0}"),
        ["infLevelPartial"] = L.T("commencée avant tes replays : au moins {0}", "started before your replays: at least {0}", "empezó antes de tus repeticiones: al menos {0}", "começou antes dos seus replays: pelo menos {0}"),
        ["infLevelOff"] = L.T("Aucune série : gagne une partie pour devenir Infini", "No run: win a match to become an Infinite", "Sin racha: gana una partida para volverte Infinito", "Sem jornada: vença uma partida para virar Infinito"),
        ["infBest"] = L.T("Record de la saison", "Season best", "Récord de la temporada", "Recorde da temporada"),
        ["infBestGame"] = L.T("victoires d'affilée · record du jeu : {0}", "wins in a row · the game's record: {0}", "victorias seguidas · récord del juego: {0}", "vitórias seguidas · recorde do jogo: {0}"),
        ["infBestOwn"] = L.T("victoires d'affilée, dans tes replays", "wins in a row, in your replays", "victorias seguidas, en tus repeticiones", "vitórias seguidas, nos seus replays"),
        ["infWins"] = L.T("Victoires", "Wins", "Victorias", "Vitórias"),
        ["infAs"] = L.T("Parties en Infini", "Matches as an Infinite", "Partidas como Infinito", "Partidas como Infinito"),
        ["infAsSub"] = L.T("{0} victoires · {1} élim.", "{0} wins · {1} elims", "{0} victorias · {1} elim.", "{0} vitórias · {1} abates"),
        ["infKillsAs"] = L.T("Élim. en Infini", "Elims as an Infinite", "Elim. como Infinito", "Abates como Infinito"),
        ["infKillsAsSub"] = L.T("{0} par partie · place moy. {1}", "{0} per match · avg place {1}", "{0} por partida · puesto medio {1}", "{0} por partida · colocação média {1}"),
        ["infInvaded"] = L.T("Parties envahies", "Matches invaded", "Partidas invadidas", "Partidas invadidas"),
        ["infInvadedSub"] = L.T("{0} Infinis sont arrivés", "{0} Infinites dropped in", "llegaron {0} Infinitos", "{0} Infinitos chegaram"),
        // Infinite Showdown: the game's pt-BR name "Confronto Infinito".
        ["infShowdowns"] = L.T("Affrontements Infinis", "Infinite Showdowns", "Enfrentamientos Infinitos", "Confrontos Infinitos"),
        ["infShowdownsSub"] = L.T("{0} victoires · {1} Infinis en face", "{0} wins · {1} Infinites against you", "{0} victorias · {1} Infinitos en contra", "{0} vitórias · {1} Infinitos contra você"),
        ["infShowdownTag"] = L.T("Affrontement Infini", "Infinite Showdown", "Enfrentamiento Infinito", "Confronto Infinito"),
        ["infCrowns"] = L.T("Couronnes de la victoire", "Victory Crowns", "Coronas de la victoria", "Coroas da Vitória"),
        ["infCrownsSub"] = L.T("comme le jeu les affiche", "as the game shows them", "como las muestra el juego", "como o jogo mostra"),
        ["infTrack"] = L.T("Parcours : éliminer des Infinis", "Track: eliminate Infinites", "Recorrido: eliminar Infinitos", "Trilha: elimine Infinitos"),
        ["infTrackSub"] = L.T("une récompense tous les 10 Infinis éliminés", "a reward every 10 Infinites eliminated", "una recompensa cada 10 Infinitos eliminados", "uma recompensa a cada 10 Infinitos eliminados"),
        ["infTrackNext"] = L.T("Prochaine : {0} à {1} (encore {2})", "Next: {0} at {1} ({2} to go)", "Siguiente: {0} en {1} (faltan {2})", "Próxima: {0} em {1} (faltam {2})"),
        ["infTrackDone"] = L.T("Parcours terminé !", "Track complete!", "¡Recorrido completo!", "Trilha completa!"),
        ["infTrackGame"] = L.T("chiffre du jeu · {0} comptés dans les replays", "the game's figure · {0} counted in the replays", "cifra del juego · {0} contados en las repeticiones", "número do jogo · {0} contados nos replays"),
        ["infTrackCounted"] = L.T("comptés dans tes replays, avec tes assistances", "counted in your replays, with your assists", "contados en tus repeticiones, con tus asistencias", "contados nos seus replays, com suas assistências"),
        ["infTrackOwn"] = L.T("{0} par toi", "{0} by you", "{0} por ti", "{0} por você"),
        ["infTrackRule"] = L.T("Comme dans le jeu, comptent les Infinis que tu as éliminés et ceux que tu as touchés avant que quelqu'un d'autre ne les achève (ton escouade ou une autre équipe).",
            "As in the game, the Infinites you eliminated count, and those you damaged before someone else finished them (your squad or another team).",
            "Como en el juego, cuentan los Infinitos que eliminaste y los que dañaste antes de que otro los rematara (tu escuadrón u otro equipo).",
            "Como no jogo, contam os Infinitos que você eliminou e os que você deu dano antes de outro finalizar (seu squad ou outra equipe)."),
        ["infTrackEdit"] = L.T("Ajuster selon le parcours du jeu", "Set from the game's track", "Ajustar según el recorrido del juego", "Acertar pela trilha do jogo"),
        ["infTrackHelp"] = L.T("Tape combien d'Infinis tu as éliminés, comme l'affiche le parcours de récompenses du jeu. Le compteur y ajoute ceux qu'il compte ensuite.",
            "Type how many Infinites you have eliminated, as the game's reward track shows. The counter adds the ones it counts afterwards.",
            "Escribe cuántos Infinitos has eliminado, como muestra el recorrido de recompensas del juego. El contador suma los que cuente después.",
            "Digite quantos Infinitos você já eliminou, como mostra a trilha de recompensas do jogo. O contador soma os que contar depois."),
        ["infTrackWhen"] = L.T("Chiffre tapé le {0}.", "Figure typed on {0}.", "Cifra escrita el {0}.", "Número digitado em {0}."),
        ["infTrackRemove"] = L.T("Retirer le chiffre", "Remove the figure", "Quitar la cifra", "Remover o número"),
        // "Win as an Invader" (v44.10): the game's pt-BR name "Vença como Invasão".
        ["infWinTrack"] = L.T("Parcours : gagne en envahisseur", "Track: win as an Invader", "Recorrido: gana como Invasor", "Trilha: Vença como Invasão"),
        ["infWinTrackSub"] = L.T("une récompense par niveau d'Infini (victoires d'affilée), depuis la mise à jour du {0}", "a reward per Infinite Level (wins in a row), since the update of {0}", "una recompensa por nivel de Infinito (victorias seguidas), desde la actualización del {0}", "uma recompensa por nível da jornada (vitórias seguidas), desde a atualização de {0}"),
        ["infWinCounted"] = L.T("plus haut niveau dans tes replays", "highest level in your replays", "nivel más alto en tus repeticiones", "maior nível nos seus replays"),
        ["infWinGame"] = L.T("chiffre du jeu · plus haut niveau dans les replays : {0}", "the game's figure · highest level in the replays: {0}", "cifra del juego · nivel más alto en las repeticiones: {0}", "número do jogo · maior nível nos replays: {0}"),
        ["infWinRule"] = L.T("Chaque étape est un niveau d'Infini : l'étape N se débloque en gagnant N parties d'affilée (la victoire qui te rend Infini est la 1re), et atteindre un niveau débloque les étapes jusqu'à lui. Être éliminé remet la série à zéro, sauf avec ta propre Ancre de l'Infini. Seules les victoires après la mise à jour comptent.",
            "Each step is an Infinite Level: step N unlocks when you win N matches in a row (the win that makes you an Infinite is the 1st), and reaching a level unlocks the steps up to it. Being eliminated resets the run, unless you used your own Infinite Anchor. Only wins after the update count.",
            "Cada paso es un nivel de Infinito: el paso N se desbloquea al ganar N partidas seguidas (la victoria que te vuelve Infinito es la 1.ª), y llegar a un nivel desbloquea los pasos hasta él. Ser eliminado reinicia la racha, salvo con tu propia Ancla del Infinito. Solo cuentan las victorias después de la actualización.",
            "Cada etapa é um nível da jornada: a etapa N sai quando você vence N partidas seguidas (a vitória que te faz virar Infinito é a 1ª), e chegar a um nível libera as etapas até ele. Ser eliminado zera a jornada, a não ser com a sua própria Âncora do Infinito. Só valem as vitórias depois da atualização."),
        ["infWinEdit"] = L.T("Ajuster selon le parcours du jeu", "Set from the game's track", "Ajustar según el recorrido del juego", "Acertar pela trilha do jogo"),
        ["infWinHelp"] = L.T("Tape combien d'étapes de « Gagne en envahisseur » tu as débloquées, comme l'affiche le jeu (Saison > Infinite Royale). Le compteur le monte quand une série de tes replays va plus loin.",
            "Type how many steps of \"Win as an Invader\" you have unlocked, as the game shows (Season > Infinite Royale). The counter raises it when a run in your replays goes further.",
            "Escribe cuántos pasos de «Gana como Invasor» has desbloqueado, como muestra el juego (Temporada > Infinite Royale). El contador lo sube cuando una racha de tus repeticiones llegue más lejos.",
            "Digite quantas etapas da \"Vença como Invasão\" você já liberou, como mostra o jogo (Temporada > Infinite Royale). O contador sobe o número quando uma jornada nos seus replays for mais longe."),
        ["infRuns"] = L.T("Séries", "Runs", "Rachas", "Jornadas"),
        ["infRunsSub"] = L.T("les plus récentes d'abord", "newest first", "las más recientes primero", "as mais recentes primeiro"),
        ["infRunActive"] = L.T("en cours", "going on", "en curso", "em andamento"),
        ["infRunEnded"] = L.T("finie à la {0}", "ended in {0}", "terminó en {0}", "terminou em {0}"),
        ["infRunLost"] = L.T("finie dans une partie sans replay", "ended in a match without replay", "terminó en una partida sin repetición", "terminou numa partida sem replay"),
        ["infRunWins"] = L.T("{0} victoires", "{0} wins", "{0} victorias", "{0} vitórias"),
        ["infRunWin1"] = L.T("1 victoire", "1 win", "1 victoria", "1 vitória"),
        ["infRunPartial"] = L.T("commencée déjà en Infini", "started already as an Infinite", "empezó ya como Infinito", "começou já como Infinito"),
        ["infRunAnchor"] = L.T("Ancre utilisée", "Anchor used", "Ancla usada", "Âncora usada"),
        ["infRunFacts"] = L.T("{0} parties · {1} élim. · {2} coffres", "{0} matches · {1} elims · {2} chests", "{0} partidas · {1} elim. · {2} cofres", "{0} partidas · {1} abates · {2} baús"),
        ["infRunInf"] = L.T("{0} Infinis éliminés", "{0} Infinites eliminated", "{0} Infinitos eliminados", "{0} Infinitos eliminados"),
        ["infAsTag"] = L.T("en Infini", "as an Infinite", "como Infinito", "como Infinito"),
        ["infNoData"] = L.T("Les parties de cette saison n'ont pas encore été lues avec la nouvelle version : elles sont analysées à nouveau à l'ouverture du compteur (si les replays sont encore sur le PC).",
            "This season's matches have not been read with the new version yet: they are analyzed again when the counter opens (if the replays are still on the PC).",
            "Las partidas de esta temporada aún no se leyeron con la versión nueva: se analizan de nuevo al abrir el contador (si las repeticiones siguen en el PC).",
            "As partidas desta temporada ainda não foram lidas com a versão nova: elas são analisadas de novo ao abrir o contador (se os replays ainda estiverem no PC)."),
        ["infNoSeason"] = L.T("Cette saison n'avait pas d'Infinis.", "This season had no Infinites.", "Esta temporada no tenía Infinitos.", "Esta temporada não tinha Infinitos."),
        ["infNoRuns"] = L.T("Aucune série pour l'instant. Gagne une partie pour devenir Infini.", "No run yet. Win a match to become an Infinite.", "Ninguna racha todavía. Gana una partida para volverte Infinito.", "Nenhuma jornada ainda. Vença uma partida para virar Infinito."),
        ["infHome"] = L.T("Série Infini", "Infinite run", "Racha", "Jornada"),
        ["infHomeSub"] = L.T("record {0} · parcours {1}", "best {0} · track {1}", "récord {0} · recorrido {1}", "recorde {0} · trilha {1}"),
        ["ovInfinite"] = L.T("Afficher la série Infini", "Show the Infinite run", "Mostrar la racha Infinito", "Mostrar a jornada do Infinito"),
        ["ovInfiniteHelp"] = L.T("Le niveau de la série (victoires d'affilée), à la fin des chiffres de l'overlay et de la page OBS.",
            "The run's level (wins in a row), last among the overlay's and the OBS page's figures.",
            "El nivel de la racha (victorias seguidas), al final de las cifras del overlay y de la página de OBS.",
            "O nível da jornada (vitórias seguidas), no fim dos números do overlay e da página do OBS."),
        // ---- The sprite collection (Elementals tab).
        ["spTabCollection"] = L.T("Collection", "Collection", "Colección", "Coleção"),
        ["spTabChests"] = L.T("Coffres par esprit", "Chests per sprite", "Cofres por espíritu", "Baús por elemental"),
        ["colBook"] = L.T("Livre de collection", "Collection book", "Libro de colección", "Livro de coleção"),
        ["colIntro"] = L.T("Coche ce que tu as déjà collecté, couronne les variantes maîtrisées et vois ce qui manque. Une victoire avec un esprit coche sa variante toute seule ; le reste, vérifie-le dans le Spritedeck du jeu.",
            "Tick what you have collected, crown the variants you mastered and see what is left. A Victory Royale with a sprite ticks its variant by itself; check the rest in the game's Spritedeck.",
            "Marca lo que ya coleccionaste, corona las variantes dominadas y mira lo que falta. Una victoria con un espíritu marca su variante sola; lo demás, compruébalo en el Spritedeck del juego.",
            "Marque o que você já coletou, coroe as variantes dominadas e veja quanto falta. Uma vitória com o elemental marca a variante sozinha; o resto, confira no Elementário do jogo."),
        ["colShare"] = L.T("Partager", "Share", "Compartir", "Compartilhar"),
        ["colShareNote"] = L.T("Ton livre en image, pour comparer avec tes amis.", "Your book as a picture, to compare with your friends.", "Tu libro en imagen, para comparar con tus amigos.", "O seu livro em imagem, para comparar com os amigos."),
        ["colShareAll"] = L.T("Tout", "Everything", "Todo", "Tudo"),
        ["colShareMissing"] = L.T("Ce qui manque", "Only what is missing", "Solo lo que falta", "Só o que falta"),
        ["colShareMissingTitle"] = L.T("Ce qui me manque", "What I am missing", "Lo que me falta", "O que me falta"),
        ["colShareDone"] = L.T("Collection complète !", "Collection complete!", "¡Colección completa!", "Coleção completa!"),
        ["colProgress"] = L.T("Progression", "Progress", "Progreso", "Progresso"),
        ["colCollected"] = L.T("Collectés", "Collected", "Coleccionados", "Coletados"),
        ["colMastered"] = L.T("Maîtrisés", "Mastered", "Dominados", "Dominados"),
        ["colWishes"] = L.T("Souhaités", "Wished", "Deseados", "Na lista de desejos"),
        ["colMarkAll"] = L.T("Tout cocher", "Mark all", "Marcar todos", "Marcar todos"),
        ["colMasterAll"] = L.T("Tout maîtriser", "Master all", "Dominar todos", "Dominar todos"),
        ["colUnmarkAll"] = L.T("Tout décocher", "Unmark all", "Desmarcar todos", "Desmarcar todos"),
        ["colUnmasterAll"] = L.T("Retirer les maîtrises", "Unmaster all", "Quitar dominios", "Tirar os domínios"),
        ["colMarkSprite"] = L.T("Tout cocher", "Mark all", "Marcar todos", "Marcar tudo"),
        ["colUnmarkSprite"] = L.T("Décocher", "Unmark", "Desmarcar", "Desmarcar"),
        ["colMasterSprite"] = L.T("Maîtriser", "Master", "Dominar", "Dominar"),
        ["colUnmasterSprite"] = L.T("Retirer", "Unmaster", "Quitar", "Tirar domínio"),
        ["colAskMark"] = L.T("Cocher les {0} formes déjà sorties comme collectées ?", "Mark the {0} forms out now as collected?", "¿Marcar las {0} formas disponibles como coleccionadas?", "Marcar as {0} formas disponíveis como coletadas?"),
        ["colAskMaster"] = L.T("Marquer les {0} formes déjà sorties comme maîtrisées (et collectées) ?", "Mark the {0} forms out now as mastered (and collected)?", "¿Marcar las {0} formas disponibles como dominadas (y coleccionadas)?", "Marcar as {0} formas disponíveis como dominadas (e coletadas)?"),
        ["colAskUnmark"] = L.T("Décocher toutes les formes ? Celles d'une victoire avec l'esprit restent cochées.", "Unmark every form? The ones from a Victory Royale with the sprite stay ticked.", "¿Desmarcar todas las formas? Las de una victoria con el espíritu siguen marcadas.", "Desmarcar todas as formas? As de uma vitória com o elemental continuam marcadas."),
        ["colAskUnmaster"] = L.T("Retirer la maîtrise de toutes les formes ?", "Remove the mastery of every form?", "¿Quitar el dominio de todas las formas?", "Tirar o domínio de todas as formas?"),
        ["colConfirm"] = L.T("Confirmer", "Confirm", "Confirmar", "Confirmar"),
        ["colCancel"] = L.T("Annuler", "Cancel", "Cancelar", "Cancelar"),
        ["colFAll"] = L.T("Tous", "All", "Todos", "Todos"),
        ["colFAllOrigins"] = L.T("Toutes origines", "All origins", "Todos los orígenes", "Todas as origens"),
        ["colFMissing"] = L.T("Manquants", "Missing", "Faltan", "Faltando"),
        ["colFWish"] = L.T("Souhaits", "Wishlist", "Deseos", "Desejos"),
        ["colSoonTag"] = L.T("Bientôt", "Coming soon", "Próximamente", "Em breve"),
        ["colAvailableOn"] = L.T("Disponible le {0}", "Available on {0}", "Disponible el {0}", "Disponível em {0}"),
        ["colGot"] = L.T("Collecté", "Collected", "Coleccionado", "Coletado"),
        ["colMissingLook"] = L.T("Manque", "Missing", "Falta", "Falta"),
        ["colMasteredLook"] = L.T("Maîtrisé", "Mastered", "Dominado", "Dominado"),
        ["colAuto"] = L.T("Collecté tout seul : victoire avec lui le {0}. Le jeu ne te l'a pas donné ? Clique pour décocher.", "Collected by itself: Victory Royale with it on {0}. The game did not give it? Click to unmark.", "Coleccionado solo: victoria con él el {0}. ¿El juego no te lo dio? Haz clic para desmarcarlo.", "Coletado sozinho: vitória com ele em {0}. O jogo não te deu? Clique para desmarcar."),
        ["colTapMark"] = L.T("Cliquer pour cocher comme collecté", "Click to mark as collected", "Haz clic para marcarlo como coleccionado", "Clique para marcar como coletado"),
        ["colTapUnmark"] = L.T("Cliquer pour décocher", "Click to unmark", "Haz clic para desmarcarlo", "Clique para desmarcar"),
        ["colCrownOn"] = L.T("Maîtriser cette variante", "Master this variant", "Dominar esta variante", "Dominar esta variante"),
        ["colCrownOff"] = L.T("Retirer la maîtrise", "Remove the mastery", "Quitar el dominio", "Tirar o domínio"),
        ["colCarriedLook"] = L.T("Portée dans {0} parties (replays)", "Carried in {0} matches (replays)", "Llevada en {0} partidas (repeticiones)", "Carregada em {0} partidas (replays)"),
        ["colCarriedLook1"] = L.T("Portée dans 1 partie (replays)", "Carried in 1 match (replays)", "Llevada en 1 partida (repeticiones)", "Carregada em 1 partida (replays)"),
        ["colCarried"] = L.T("{0} parties · {1} min", "{0} matches · {1} min", "{0} partidas · {1} min", "{0} partidas · {1} min"),
        ["colCarried1"] = L.T("1 partie · {1} min", "1 match · {1} min", "1 partida · {1} min", "1 partida · {1} min"),
        ["colWishTip"] = L.T("Liste de souhaits", "Wishlist", "Lista de deseos", "Lista de desejos"),
        ["colInfo"] = L.T("Pouvoir et parties", "Ability and matches", "Habilidad y partidas", "Habilidade e partidas"),
        ["colAbility"] = L.T("Pouvoir", "Ability", "Habilidad", "Habilidade"),
        ["colInReplays"] = L.T("Dans tes replays", "In your replays", "En tus repeticiones", "Nos seus replays"),
        ["colCalendar"] = L.T("Calendrier des esprits", "Sprite calendar", "Calendario de espíritus", "Calendário de Elementais"),
        ["colLaunch"] = L.T("Lancement", "Launch", "Lanzamiento", "Lançamento"),
        ["colSecretSprite"] = L.T("Esprit secret", "Secret sprite", "Espíritu secreto", "Elemental secreto"),
        ["colNew"] = L.T("Nouveau", "New", "Nuevo", "Novo"),
        ["colFormsN"] = L.T("{0} formes", "{0} looks", "{0} formas", "{0} formas"),
        ["colPlusLook"] = L.T("+ Forme", "+ Look", "+ Forma", "+ Variante"),
        ["colSecretLook"] = L.T("secrète", "secret", "secreta", "secreta"),
        ["colAllSprites"] = L.T("Tous les esprits", "Every sprite", "Todos los espíritus", "Todos os elementais"),
        ["colSpritesN"] = L.T("{0} esprits", "{0} sprites", "{0} espíritus", "{0} elementais"),
        ["colSecretLookNote"] = L.T("Une nouvelle forme pour chaque esprit, son nom n'est pas encore révélé.", "A new look for every sprite, its name not revealed yet.", "Una forma nueva para cada espíritu, su nombre aún no revelado.", "Uma variante nova para cada elemental, o nome ainda não foi revelado."),
        ["colOutSprite"] = L.T("Déjà en jeu : joue avec lui et l'app le révèle.", "Out now: play with it and the app reveals it.", "Ya en el juego: juega con él y la app lo revela.", "Já no jogo: jogue com ele e o app revela."),
        ["colOutLook"] = L.T("Déjà en jeu : elle apparaît sur les cartes dès que tu joues avec.", "Out now: it shows on the cards once you play with it.", "Ya en el juego: aparece en las tarjetas al jugar con ella.", "Já no jogo: aparece nos cartões quando você jogar com ela."),
        ["colOutGroup"] = L.T("Secrets déjà en jeu", "Secrets out now", "Secretos ya en el juego", "Secretos já no jogo"),
        ["colRevealed"] = L.T("Révélés dans tes replays", "Revealed in your replays", "Revelados en tus repeticiones", "Revelados nos seus replays"),
        ["colLeaves"] = L.T("Part le {0}", "Leaves {0}", "Sale el {0}", "Sai em {0}"),
        ["colLeft"] = L.T("Parti le {0}", "Left {0}", "Salió el {0}", "Saiu em {0}"),
        ["colCalNote"] = L.T("Les formes revenues du coffre gardent la collecte et la maîtrise des saisons précédentes : coche ici ce que tu avais déjà.",
            "Forms back from the vault keep what you collected and mastered in earlier seasons: tick here what you already had.",
            "Las formas que regresan conservan lo coleccionado y dominado en temporadas anteriores: marca aquí lo que ya tenías.",
            "As formas que voltaram do cofre mantêm a coleta e o domínio das temporadas anteriores: marque aqui o que você já tinha."),
        ["colEmpty"] = L.T("Aucun esprit avec ce filtre.", "No sprite with this filter.", "Ningún espíritu con este filtro.", "Nenhum elemental com esse filtro."),
        ["heroKillsSub"] = L.T("comptées dans tes replays", "counted in your replays", "contadas en tus repeticiones", "contados nos seus replays"),
        ["heroKillsGame"] = L.T("onglet Carrière · {0} comptées dans les replays", "Career tab · {0} counted in the replays", "pestaña Carrera · {0} contadas en las repeticiones", "aba Carreira · {0} contados nos replays"),
        ["heroKillsLast14"] = L.T("éliminations, 14 derniers jours", "eliminations, last 14 days", "eliminaciones, últimos 14 días", "abates, últimos 14 dias"),
        ["killsShort"] = L.T("élim.", "elims", "elim.", "abates"),
        ["chestsTile"] = L.T("Coffres", "Chests", "Cofres", "Baús"),
        ["chestsAllOnly"] = L.T("Ajouter des coffres à la main : dans « Toutes les saisons »", "Add chests by hand: in \"All seasons\"", "Añadir cofres a mano: en «Todas las temporadas»", "Adicionar baús à mão: em \"Todas as temporadas\""),
        ["mapGone"] = L.T("La carte de cette saison n'est plus disponible : Fortnite a changé d'île. Ses parties restent dans le rapport et dans l'onglet Saisons.",
            "This season's map is no longer available: Fortnite changed islands. Its matches stay in the report and in the Seasons tab.",
            "El mapa de esta temporada ya no está disponible: Fortnite cambió de isla. Sus partidas siguen en el informe y en la pestaña Temporadas.",
            "O mapa desta temporada não está mais disponível: o Fortnite mudou de ilha. As partidas dela continuam no relatório e na aba Temporadas."),
        ["veEmptyT"] = L.T("Aucun véhicule pour l'instant", "No vehicles yet", "Aún no hay vehículos", "Nenhum veículo ainda"),
        ["veEmpty"] = L.T("Monte dans un véhicule et fonce dans les coffres : chaque coffre détruit est associé au véhicule où tu étais.",
            "Get in a vehicle and drive into chests: each chest destroyed is tied to the vehicle you were in.",
            "Sube a un vehículo y choca contra los cofres: cada cofre destruido se asocia al vehículo en el que ibas.",
            "Entre num veículo e passe por cima dos baús: cada baú destruído fica ligado ao veículo em que você estava."),
        ["veOld"] = L.T("Tes parties ont été analysées avant cette version : les replays encore sur le PC sont analysés de nouveau, les plus anciens n'ont pas cette info.",
            "Your matches were analyzed before this version: replays still on your PC are analyzed again, older ones do not have this.",
            "Tus partidas se analizaron antes de esta versión: los replays que siguen en el PC se analizan de nuevo, los más antiguos no tienen este dato.",
            "Suas partidas foram analisadas antes desta versão: os replays que ainda estão no PC são analisados de novo, os mais antigos não têm essa informação."),
        ["veIntro"] = L.T("{0} coffres depuis un véhicule en {1} parties · {2} min au volant · {3} km.",
            "{0} chests from a vehicle in {1} matches · {2} min driving · {3} km.",
            "{0} cofres desde un vehículo en {1} partidas · {2} min al volante · {3} km.",
            "{0} baús de dentro de um veículo em {1} partidas · {2} min ao volante · {3} km."),
        ["veShare"] = L.T("{0} des {1} coffres que tu as détruits l'ont été en véhicule ({2}%).",
            "{0} of the {1} chests you destroyed were destroyed from a vehicle ({2}%).",
            "{0} de los {1} cofres que destruiste fueron desde un vehículo ({2}%).",
            "{0} dos {1} baús que você destruiu foram de dentro de um veículo ({2}%)."),
        ["veUnrec"] = L.T("Dans {1} parties, Fortnite n'a pas enregistré tout ce que le véhicule a cassé : {0} tas de butin le long de tes trajets sans coffre pour les expliquer (ces coffres manquent au total).",
            "In {1} matches Fortnite did not record everything the vehicle broke: {0} loot piles along your drives with no chest to explain them (those chests are missing from the total).",
            "En {1} partidas Fortnite no grabó todo lo que rompió el vehículo: {0} montones de botín en tus trayectos sin cofre que los explique (esos cofres faltan en el total).",
            "Em {1} partidas o Fortnite não gravou tudo o que o veículo quebrou: {0} pilhas de loot pelo caminho sem baú que as explique (esses baús ficam fora do total)."),
        ["veFoot"] = L.T("À pied", "On foot", "A pie", "A pé"),
        ["veFootSub"] = L.T("pour comparer", "to compare", "para comparar", "para comparar"),
        ["vePerKm"] = L.T("par km", "per km", "por km", "por km"),
        ["veUsed1"] = L.T("{0} partie · {1} trajets · {2} min · {3} km", "{0} match · {1} rides · {2} min · {3} km", "{0} partida · {1} trayectos · {2} min · {3} km", "{0} partida · {1} viagens · {2} min · {3} km"),
        ["veUsed"] = L.T("{0} parties · {1} trajets · {2} min · {3} km", "{0} matches · {1} rides · {2} min · {3} km", "{0} partidas · {1} trayectos · {2} min · {3} km", "{0} partidas · {1} viagens · {2} min · {3} km"),
        ["veSkin"] = L.T("Les voitures sous licence (Mercedes, Lamborghini…) comptent avec leur modèle de base : le replay ne les distingue pas.",
            "Licensed cars (Mercedes, Lamborghini…) count with their base model: the replay does not tell them apart.",
            "Los coches con licencia (Mercedes, Lamborghini…) cuentan con su modelo base: el replay no los distingue.",
            "Carros licenciados (Mercedes, Lamborghini…) contam junto com o modelo base: o replay não diferencia."),
        ["account"] = L.T("Compte", "Account", "Cuenta", "Conta"),
        ["recent"] = L.T("le plus récent en haut", "newest first", "lo más reciente arriba", "mais recentes no topo"),
        ["today"] = L.T("aujourd'hui", "today", "hoy", "hoje"),
        ["last14"] = L.T("14 derniers jours", "last 14 days", "últimos 14 días", "últimos 14 dias"),
        ["lastShort"] = L.T("Dernière", "Last", "Última", "Última"),
        ["avgShort"] = L.T("Moyenne", "Average", "Media", "Média"),
        ["every"] = L.T("1 tous les {0} coffres", "1 every {0} chests", "1 cada {0} cofres", "1 a cada {0} baús"),
        ["openInBrowser"] = L.T("Ouvrir dans le navigateur", "Open in the browser", "Abrir en el navegador", "Abrir no navegador"),
        ["achievementsSub"] = L.T("détails dans le rapport", "details in the report", "detalles en el informe", "detalhes no relatório"),
        ["avgTile"] = L.T("Moyenne par partie", "Average per match", "Media por partida", "Média por partida"),
        ["inMatches"] = L.T("sur {0} parties", "over {0} matches", "en {0} partidas", "em {0} partidas"),
        ["goalDone"] = L.T("objectif atteint", "goal reached", "meta cumplida", "meta batida"),
        ["goalLeft"] = L.T("encore {0} coffres", "{0} chests to go", "faltan {0} cofres", "faltam {0} baús"),
        ["discordHelp"] = L.T("Optionnel : colle le webhook d'un salon (Paramètres du salon → Intégrations → Webhooks). Un message par partie, seulement quand une des alertes activées ci-dessous arrive : les temps forts en haut, les chiffres de la partie en bas. Rien d'autre n'est envoyé, sauf le replay si tu le choisis ; vide = désactivé.",
            "Optional: paste a channel's webhook (Channel settings → Integrations → Webhooks). One message per match, only when one of the alerts turned on below happens: the highlights on top, the match's figures below. Nothing else is sent, except the replay if you choose so; empty = off.",
            "Opcional: pega el webhook de un canal (Ajustes del canal → Integraciones → Webhooks). Un mensaje por partida, solo cuando ocurre una de las alertas activadas abajo: lo destacado arriba, los números de la partida abajo. No se envía nada más, salvo el replay si lo eliges; vacío = desactivado.",
            "Opcional: cole o webhook de um canal (Configurações do canal → Integrações → Webhooks). Uma mensagem por partida, só quando acontece um dos alertas ligados abaixo: os destaques em cima e os números da partida embaixo. Nada mais é enviado, a não ser o replay, se você escolher; vazio = desligado."),
        ["discordUrl"] = L.T("Webhook du salon", "Channel webhook", "Webhook del canal", "Webhook do canal"),
        ["discordTest"] = L.T("Tester", "Test", "Probar", "Testar"),
        ["discordSent"] = L.T("Message de test envoyé : regarde le salon.", "Test message sent: check the channel.", "Mensaje de prueba enviado: mira el canal.", "Mensagem de teste enviada: confira o canal."),
        ["dReplay"] = L.T("Joindre le replay", "Attach the replay", "Adjuntar el replay", "Anexar o replay"),
        ["dReplayHelp"] = L.T("Le fichier .replay de la partie, pour la revoir dans Fortnite ou sur un site de replays. Souvent 2 à 10 Mo. Si le serveur le refuse (10 Mo sans boost), une version allégée part à la place, sans les checkpoints (environ la moitié, un peu moins nette) ; si même elle ne passe pas, le message part sans replay.",
            "The match's .replay file, to watch it in Fortnite or on a replay site. Usually 2 to 10 MB. If the server refuses it (10 MB without boosts), a light version goes instead, without checkpoints (about half the size, a little less sharp); if even that does not fit, the message goes without the replay.",
            "El archivo .replay de la partida, para verla en Fortnite o en un sitio de replays. Suele pesar de 2 a 10 MB. Si el servidor lo rechaza (10 MB sin mejoras), va una versión ligera, sin los checkpoints (más o menos la mitad, un poco menos nítida); si ni esa cabe, el mensaje va sin replay.",
            "O arquivo .replay da partida, para ver no Fortnite ou num site de replays. Costuma ter de 2 a 10 MB. Se o servidor recusar (10 MB sem impulso), vai uma versão leve, sem os checkpoints (mais ou menos a metade, com um pouco menos de qualidade); se nem ela couber, a mensagem vai sem o replay."),
        ["dReplayOff"] = L.T("Non", "No", "No", "Não"),
        ["dReplayWins"] = L.T("Seulement les victoires", "Only victories", "Solo victorias", "Só nas vitórias"),
        ["dReplayAll"] = L.T("Chaque message", "Every message", "Cada mensaje", "Em toda mensagem"),
        ["dgMatch"] = L.T("Partie", "Match", "Partida", "Partida"),
        ["dgRun"] = L.T("Infini", "Infinite", "Infinito", "Infinito"),
        ["dgMarks"] = L.T("Étapes", "Milestones", "Hitos", "Marcos"),
        ["dWin"] = L.T("Victoire", "Victory", "Victoria", "Vitória"),
        ["dWinHelp"] = L.T("Top 1.", "Victory Royale.", "Victoria magistral.", "Vitória Royale."),
        ["dKills"] = L.T("Beaucoup d'éliminations", "Many eliminations", "Muchas eliminaciones", "Muitos abates"),
        ["dChests"] = L.T("Beaucoup de coffres", "Many chests", "Muchos cofres", "Muitos baús"),
        ["dFrom"] = L.T("À partir de ce nombre dans une partie.", "From this many in one match.", "Desde este número en una partida.", "A partir deste número numa partida."),
        ["dEvery"] = L.T("Chaque partie", "Every match", "Cada partida", "Toda partida"),
        ["dEveryHelp"] = L.T("Publie même sans temps fort.", "Posts even without a highlight.", "Publica aunque no haya nada destacado.", "Posta mesmo sem destaque."),
        ["dRunUp"] = L.T("La série monte", "Run goes up", "La racha sube", "Jornada subiu"),
        ["dRunUpHelp"] = L.T("Chaque victoire d'affilée en Infini.", "Each win in a row as an Infinite.", "Cada victoria seguida como Infinito.", "Cada vitória seguida como Infinito."),
        ["dRunEnd"] = L.T("Fin de la série", "Run over", "Fin de la racha", "Fim da jornada"),
        ["dRunEndHelp"] = L.T("Combien de victoires elle a duré et où elle s'est terminée.", "How many wins it lasted and where it ended.", "Cuántas victorias duró y dónde terminó.", "Quantas vitórias durou e onde terminou."),
        ["dGoals"] = L.T("Objectifs atteints", "Goals reached", "Metas cumplidas", "Metas batidas"),
        ["dGoalsHelp"] = L.T("De coffres et d'éliminations.", "Chests and eliminations.", "De cofres y de eliminaciones.", "De baús e de abates."),
        ["dRecords"] = L.T("Nouveaux records", "New records", "Nuevos récords", "Novos recordes"),
        ["dSession"] = L.T("Résumé de la session", "Session summary", "Resumen de la sesión", "Resumo da sessão"),
        ["dSessionHelp"] = L.T("Quand Fortnite se ferme.", "When Fortnite closes.", "Cuando Fortnite se cierra.", "Quando o Fortnite fecha."),
        ["saved"] = L.T("Enregistré.", "Saved.", "Guardado.", "Salvo."),
        ["theme"] = L.T("Thème", "Theme", "Tema", "Tema"),
        ["themeHelp"] = L.T("Couleurs, langue et heures de la fenêtre, du rapport et de l'overlay.", "Colors, language and times of the window, the report and the overlay.",
            "Colores, idioma y horas de la ventana, del informe y del overlay.", "Cores, idioma e horários da janela, do relatório e do overlay."),
        ["clock"] = L.T("Horloge", "Clock", "Reloj", "Relógio"),
        ["clockAuto"] = L.T("Comme Windows ({0})", "Same as Windows ({0})", "Como Windows ({0})", "Igual ao Windows ({0})"),
        ["clock12"] = L.T("12 heures (10:54 PM)", "12-hour (10:54 PM)", "12 horas (10:54 PM)", "12 horas (10:54 PM)"),
        ["clock24"] = L.T("24 heures (22:54)", "24-hour (22:54)", "24 horas (22:54)", "24 horas (22:54)"),
        ["h12"] = L.T("12 h", "12-hour", "12 h", "12 horas"),
        ["h24"] = L.T("24 h", "24-hour", "24 h", "24 horas"),
        ["tray"] = L.T("Réduire dans la zone de notification", "Minimize to the notification area", "Minimizar al área de notificación", "Minimizar para a área de notificação"),
        ["trayHelp"] = L.T("Réduite, la fenêtre va à côté de l'horloge (parfois derrière la petite flèche ^) au lieu de la barre des tâches. Le compteur continue de compter.",
            "When minimized, the window goes next to the clock (sometimes behind the small ^ arrow) instead of the taskbar. The counter keeps counting.",
            "Al minimizarla, la ventana va junto al reloj (a veces detrás de la flechita ^) en lugar de la barra de tareas. El contador sigue contando.",
            "Ao minimizar, a janela vai para perto do relógio (às vezes atrás da setinha ^) em vez da barra de tarefas. O contador continua contando."),
        ["footerWindow"] = L.T("La croix de la fenêtre ferme le compteur (après confirmation).", "The close button of the window stops the counter (after asking).", "La cruz de la ventana cierra el contador (tras confirmarlo).", "O botão de fechar da janela para o contador (depois de perguntar)."),
        ["withFortnite"] = L.T("Ouvrir avec Fortnite", "Open with Fortnite", "Abrir con Fortnite", "Abrir com o Fortnite"),
        ["withFortniteHelp"] = L.T("Un petit processus invisible attend Fortnite et ouvre le compteur, qui se ferme après.", "A tiny invisible process waits for Fortnite and opens the counter, which closes afterwards.", "Un pequeño proceso invisible espera a Fortnite y abre el contador, que se cierra después.", "Um processo minúsculo e invisível espera o Fortnite e abre o contador, que fecha depois."),
        ["updates"] = L.T("Mises à jour", "Updates", "Actualizaciones", "Atualizações"),
        ["upPrompt"] = L.T("Proposées", "Offered", "Propuestas", "Oferecidas"),
        ["upAuto"] = L.T("Installées automatiquement", "Installed automatically", "Instaladas automáticamente", "Instaladas automaticamente"),
        ["upOff"] = L.T("Désactivées", "Off", "Desactivadas", "Desligadas"),
        ["profile"] = L.T("Compte (profil)", "Account (profile)", "Cuenta (perfil)", "Conta (perfil)"),
        ["demos"] = L.T("Dossier des replays", "Replays folder", "Carpeta de repeticiones", "Pasta dos replays"),
        ["demosMissing"] = L.T("Introuvable : Fortnite le crée à la première partie enregistrée.", "Not found: Fortnite creates it with the first recorded match.", "No encontrada: Fortnite la crea con la primera partida grabada.", "Não encontrada: o Fortnite cria ela com a primeira partida gravada."),
        ["save"] = L.T("Enregistrer", "Save", "Guardar", "Salvar"),
        ["editChests"] = L.T("Modifier mon nombre de coffres", "Edit my number of chests", "Modificar mi número de cofres", "Editar meu número de baús"),
        ["close"] = L.T("Fermer", "Close", "Cerrar", "Fechar"),
        ["manual"] = L.T("Coffres ajoutés à la main", "Chests added by hand", "Cofres añadidos a mano", "Baús adicionados manualmente"),
        ["manualHelp"] = L.T("Les coffres ouverts avant d'utiliser le compteur. Chaque nombre s'ajoute à ce que tu as déjà ajouté (un nombre négatif en retire) ; la croix annule un ajout.", "The chests opened before using the counter. Each number is added to what you already added (a negative number removes some); the cross undoes an addition.", "Los cofres abiertos antes de usar el contador. Cada número se suma a lo que ya añadiste (un número negativo quita cofres); la cruz anula un añadido.", "Os baús abertos antes de usar o contador. Cada número é somado ao que você já adicionou (um número negativo remove); o X desfaz uma adição."),
        ["manualTotal"] = L.T("Ajoutés à la main : {0}", "Added by hand: {0}", "Añadidos a mano: {0}", "Adicionados manualmente: {0}"),
        ["addBtn"] = L.T("Ajouter", "Add", "Añadir", "Adicionar"),
        ["removeEntry"] = L.T("Annuler cet ajout", "Undo this addition", "Anular este añadido", "Desfazer esta adição"),
        ["thisWeek"] = L.T("Ouverts cette semaine", "Opened this week", "Abiertos esta semana", "Abertos nesta semana"),
        ["thisWeekHelp"] = L.T("comptent aussi pour les trésors hebdo de la semaine {0}", "also count for the weekly treasures of week {0}", "cuentan también para los tesoros semanales de la semana {0}", "também contam para os tesouros semanais da semana {0}"),
        ["estimate"] = L.T("Ou estimer à partir de tes parties", "Or estimate from your matches", "O estimar a partir de tus partidas", "Ou estimar pelas suas partidas"),
        ["estimateHelp"] = L.T("Nombre de parties Battle Royale de la saison, dans Fortnite : Carrière → Statistiques.", "Number of Battle Royale matches this season, in Fortnite: Career → Stats.", "Número de partidas de Battle Royale de la temporada, en Fortnite: Carrera → Estadísticas.", "Número de partidas de Battle Royale nesta temporada, no Fortnite: Carreira → Estatísticas."),
        ["career"] = L.T("Parties jouées", "Matches played", "Partidas jugadas", "Partidas jogadas"),
        ["compute"] = L.T("Calculer", "Compute", "Calcular", "Calcular"),
        ["add"] = L.T("Ajouter {0} coffres", "Add {0} chests", "Añadir {0} cofres", "Adicionar {0} baús"),
        ["estimateTooFew"] = L.T("Il faut au moins {0} parties comptées pour une moyenne fiable.", "At least {0} counted matches are needed for a reliable average.", "Hacen falta al menos {0} partidas contadas para una media fiable.", "São necessárias pelo menos {0} partidas contadas para uma média confiável."),
        ["estimateNothing"] = L.T("Rien à ajouter : tes parties comptées couvrent déjà ce nombre.", "Nothing to add: your counted matches already cover that number.", "Nada que añadir: tus partidas contadas ya cubren ese número.", "Nada a adicionar: suas partidas contadas já cobrem esse número."),
        ["dataFolder"] = L.T("Ouvrir le dossier des données", "Open the data folder", "Abrir la carpeta de datos", "Abrir a pasta de dados"),
        ["errorLog"] = L.T("Ouvrir le journal d'erreurs", "Open the error log", "Abrir el registro de errores", "Abrir o log de erros"),
        ["issue"] = L.T("Signaler un problème (GitHub)", "Report a problem (GitHub)", "Informar de un problema (GitHub)", "Informar um problema (GitHub)"),
        ["project"] = L.T("Page du projet (GitHub)", "Project page (GitHub)", "Página del proyecto (GitHub)", "Página do projeto (GitHub)"),
        ["helpText"] = L.T("Le compteur lit les replays que Fortnite enregistre et compte tes coffres quelques secondes après chaque partie (Battle Royale de la saison et Reload). Laisse-le ouvert pendant que tu joues : tu peux réduire la fenêtre, il continue de compter.",
            "The counter reads the replays Fortnite saves and counts your chests a few seconds after each match (the season's Battle Royale and Reload). Keep it open while you play: you can minimize the window, it keeps counting.",
            "El contador lee las repeticiones que guarda Fortnite y cuenta tus cofres unos segundos después de cada partida (el Battle Royale de la temporada y Reload). Déjalo abierto mientras juegas: puedes minimizar la ventana, sigue contando.", "O contador lê os replays que o Fortnite salva e conta seus baús alguns segundos depois de cada partida (o Battle Royale da temporada e o Reload). Deixe ele aberto enquanto joga: você pode minimizar a janela, ele continua contando."),
        ["uninstall"] = L.T("Désinstaller AFTERMATCH", "Uninstall AFTERMATCH", "Desinstalar AFTERMATCH", "Desinstalar o AFTERMATCH"),
        ["keepData"] = L.T("Garder mon historique et mes réglages", "Keep my history and settings", "Conservar mi historial y mis ajustes", "Manter meu histórico e configurações"),
        ["deleteData"] = L.T("Tout supprimer", "Delete everything", "Borrarlo todo", "Apagar tudo"),
        ["uninstallConfirm"] = L.T("Désinstaller maintenant ? AFTERMATCH se ferme et son fichier .exe est supprimé.", "Uninstall now? AFTERMATCH closes and its .exe file is deleted.", "¿Desinstalar ahora? AFTERMATCH se cierra y se borra su archivo .exe.", "Desinstalar agora? O AFTERMATCH fecha e o arquivo .exe dele é apagado."),
        ["quit"] = L.T("Quitter le compteur", "Quit the counter", "Salir del contador", "Sair do contador"),
        ["quitConfirm"] = L.T("Arrêter le compteur ? Les parties jouées ensuite ne seront comptées qu'à sa prochaine ouverture.", "Stop the counter? Matches played afterwards are only counted when it is opened again.", "¿Detener el contador? Las partidas jugadas después solo se cuentan cuando se vuelva a abrir.", "Parar o contador? As partidas jogadas depois só serão contadas quando ele for aberto de novo."),
        ["closed"] = L.T("Le compteur est arrêté. Tu peux fermer cette fenêtre.", "The counter is stopped. You can close this window.", "El contador está detenido. Puedes cerrar esta ventana.", "O contador está parado. Você pode fechar esta janela."),
        ["offline"] = L.T("AFTERMATCH ne répond plus (fermé ?). Relance-le.", "AFTERMATCH does not answer (closed?). Start it again.", "AFTERMATCH no responde (¿cerrado?). Vuelve a abrirlo.", "O AFTERMATCH não responde (fechado?). Abra de novo."),
        ["footer"] = L.T("Fermer cette fenêtre ne coupe pas le compteur.", "Closing this window does not stop the counter.", "Cerrar esta ventana no detiene el contador.", "Fechar esta janela não para o contador."),
    };

    public static string Html(string token) => Template.Replace("__TOKEN__", token).Replace("__FONT__", ReportWriter.FontFaceCss).Replace("__PENCIL__", ReportWriter.PencilIcon).Replace("__THEMES__", Themes.Css).Replace("__ICONS__", Icons.Json());

    private const string Template = """
        <!doctype html><html><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
        <title>AFTERMATCH</title>
        <style>__FONT__
        /* Design tokens. Pirate (default): parchment panels, wooden side bar, Pirata One titles. */
        :root{--bg:#101a22;--bgimg:none;--ink:#f2e6c9;--muted:#b8b0a0;
          --side:linear-gradient(180deg,#33200f,#24170c);--sideline:#4a3218;--sideink:#d9c39b;--sidemuted:#b59a73;--navon:#f2e6c9;--navonink:#2a1c0f;--navicon:#7a4a1e;--logo:#7a4a1e;--logoink:#ffd36a;--logoline:#e7b440;
          --surface:#f2e6c9;--sink:#2a1c0f;--smuted:#6b5a44;--sline:#d8c59c;--strack:#e4d3ad;--sdash:dashed;--kicon:#a9701f;--accent:#b9821c;--ring:#b9821c;
          --btn:#7a4a1e;--btnink:#fbecc4;--btnline:#e7b440;--ghost:transparent;--ghostink:#f2e6c9;--ghostline:#c9a24f;
          --herobg:radial-gradient(120% 140% at 100% 0,#93602c 0,#7a4a1e 55%,#62391a 100%);--heroline:#e7b440;--heroink:#ffd36a;--herotext:#f3dfb4;--herokey:#f3cf7a;--herobar:rgba(255,211,106,.28);--herobarhi:#ffd36a;--herostrong:#ffffff;
          --title:#f0c057;--ptitle:#7a4a1e;--tfont:"Pirata One","Segoe UI",serif;--tweight:400;--tstyle:normal;--ttrans:none;--tsize:36px;--psize:22px;--nstyle:normal;
          --field:#fffaf0;--fieldink:#2a1c0f;--fieldline:#d8c59c;--optbg:#fffaf0;--optink:#2a1c0f;
          --ok:#2f8a4a;--warnc:#b87510;--err:#c0392b;--tre:#7b4fc9;--info:#2a7f9e;--team:#1f7f7a;--warn:#a3361f;--glass:none;--shadow:none}
        :root[data-accent="noite"]{--bg:#0b1016;--ink:#e7edf4;--muted:#7d8ea3;
          --side:#0e151d;--sideline:#18222e;--sideink:#9fb0c3;--sidemuted:#6f8196;--navon:#18222e;--navonink:#ffffff;--navicon:#f2b84b;--logo:#f2b84b;--logoink:#1a1206;--logoline:#f2b84b;
          --surface:#121a24;--sink:#e7edf4;--smuted:#8b9bb0;--sline:#1c2734;--strack:#223041;--sdash:solid;--kicon:#f2b84b;--accent:#f2b84b;--ring:#f2b84b;
          --btn:#f2b84b;--btnink:#1a1206;--btnline:#f2b84b;--ghost:#18222e;--ghostink:#cfd9e4;--ghostline:#18222e;
          --herobg:#121a24;--heroline:#1c2734;--heroink:#ffffff;--herotext:#8b9bb0;--herokey:#f2b84b;--herobar:#243243;--herobarhi:#f2b84b;--herostrong:#5fd38d;
          --title:#ffffff;--ptitle:#e7edf4;--tfont:"Segoe UI",system-ui,sans-serif;--tweight:700;--tsize:26px;--psize:16px;
          --field:#0e151d;--fieldink:#e7edf4;--fieldline:#243243;--optbg:#121a24;--optink:#e7edf4;
          --ok:#5fd38d;--warnc:#f2b84b;--err:#ff6b5b;--tre:#b48cff;--info:#5bb8e0;--team:#3fbf8f;--warn:#ff6b5b}
        :root[data-accent="arena"]{--bg:#0d0b2b;--bgimg:radial-gradient(80% 60% at 85% 0,#3b1d8f 0,transparent 60%),radial-gradient(70% 60% at 0 100%,#0f4f9c 0,transparent 60%);--ink:#ffffff;--muted:#a9a6e0;
          --side:rgba(255,255,255,.04);--sideline:rgba(255,255,255,.08);--sideink:#c6c3f5;--sidemuted:#a9a6e0;--navon:linear-gradient(90deg,#ffe14d,#ffc21c);--navonink:#1d1240;--navicon:#1d1240;--logo:linear-gradient(135deg,#ffe14d,#ff9f1c);--logoink:#2a1300;--logoline:transparent;
          --surface:rgba(255,255,255,.06);--sink:#ffffff;--smuted:#a9a6e0;--sline:rgba(255,255,255,.1);--strack:rgba(255,255,255,.12);--sdash:solid;--kicon:#ffe14d;--accent:#ffe14d;--ring:#ffe14d;
          --btn:linear-gradient(90deg,#ffe14d,#ffc21c);--btnink:#1d1240;--btnline:transparent;--ghost:rgba(255,255,255,.08);--ghostink:#ffffff;--ghostline:rgba(255,255,255,.08);
          --herobg:linear-gradient(120deg,#2b6bff 0%,#7a3cff 60%,#b42cff 100%);--heroline:transparent;--heroink:#ffffff;--herotext:#e8e4ff;--herokey:#e8e4ff;--herobar:rgba(255,255,255,.28);--herobarhi:#ffe14d;--herostrong:#ffe14d;
          --title:#ffffff;--ptitle:#ffffff;--tfont:Bahnschrift,"Segoe UI",sans-serif;--tweight:700;--tstyle:italic;--ttrans:uppercase;--tsize:28px;--psize:16px;--nstyle:italic;
          --field:rgba(255,255,255,.08);--fieldink:#ffffff;--fieldline:rgba(255,255,255,.16);--optbg:#1b1640;--optink:#ffffff;
          --ok:#3ff0a0;--warnc:#ffe14d;--err:#ff6b7a;--tre:#d4b0ff;--info:#7fd3ff;--team:#3ff0a0;--warn:#ff6b7a;--glass:blur(8px);--shadow:0 18px 50px rgba(90,60,255,.35)}
        :root[data-accent="brasil"]{--bg:#062b1b;--ink:#eaf4e4;--muted:#a8c6b0;--side:#04200f;--sideline:#0d3d24;--sideink:#cfe6d4;--sidemuted:#8fb39a;--navon:#ffdf00;--navonink:#062b1b;--navicon:#002776;--logo:#002776;--logoink:#ffdf00;--logoline:#ffdf00;
          --surface:#f6f8ee;--sink:#0d2617;--smuted:#4d6a55;--sline:#cfdcc2;--strack:#e3ecd6;--kicon:#1f9e4f;--accent:#1f9e4f;--ring:#1f9e4f;--btn:#002776;--btnink:#ffffff;--btnline:#ffdf00;--ghostink:#eaf4e4;--ghostline:#ffdf00;
          --herobg:linear-gradient(135deg,#003a9c,#002776);--heroline:#ffdf00;--heroink:#ffdf00;--herotext:#e6eeff;--herokey:#a9c6ff;--herobar:rgba(255,223,0,.28);--herobarhi:#ffdf00;--title:#ffdf00;--ptitle:#002776;--field:#ffffff;--fieldink:#0d2617;--fieldline:#cfdcc2}
        :root[data-accent="neon"]{--bg:#0e0a1c;--ink:#ece6ff;--muted:#a99fc9;--side:#140d29;--sideline:#2b1d4f;--sideink:#d6c9ff;--sidemuted:#9d8fc7;--navon:#ff5fd8;--navonink:#1a0b2e;--navicon:#1a0b2e;--logo:#2b0f52;--logoink:#5ef1ff;--logoline:#ff5fd8;
          --surface:#f5f0ff;--sink:#1d1233;--smuted:#5f5480;--sline:#ddd0f5;--strack:#ebe2fb;--kicon:#b45cff;--accent:#b45cff;--ring:#b45cff;--btn:#2b0f52;--btnink:#f3e8ff;--btnline:#ff5fd8;--ghostink:#ece6ff;--ghostline:#ff5fd8;
          --herobg:linear-gradient(135deg,#3a1170,#2b0f52);--heroline:#ff5fd8;--heroink:#5ef1ff;--herotext:#f3e8ff;--herokey:#ff9be9;--herobar:rgba(94,241,255,.28);--herobarhi:#5ef1ff;--title:#ff5fd8;--ptitle:#2b0f52;--field:#ffffff;--fieldink:#1d1233;--fieldline:#ddd0f5}
        :root[data-accent="gelo"]{--bg:#0b1a2b;--ink:#e6f1fb;--muted:#9fb6cc;--side:#08131f;--sideline:#163049;--sideink:#cfe3f5;--sidemuted:#8fa9c2;--navon:#7fd3ff;--navonink:#0b1a2b;--navicon:#0f3c66;--logo:#0f3c66;--logoink:#bff0ff;--logoline:#7fd3ff;
          --surface:#f1f7fc;--sink:#0f2236;--smuted:#4d6680;--sline:#cfe0ee;--strack:#e2edf6;--kicon:#3a9be0;--accent:#3a9be0;--ring:#3a9be0;--btn:#0f3c66;--btnink:#e6f4ff;--btnline:#7fd3ff;--ghostink:#e6f1fb;--ghostline:#7fd3ff;
          --herobg:linear-gradient(135deg,#15528a,#0f3c66);--heroline:#7fd3ff;--heroink:#bff0ff;--herotext:#e6f4ff;--herokey:#9ad9ff;--herobar:rgba(191,240,255,.28);--herobarhi:#bff0ff;--title:#7fd3ff;--ptitle:#0f3c66;--field:#ffffff;--fieldink:#0f2236;--fieldline:#cfe0ee}
        :root[data-accent="lava"]{--bg:#1c0b07;--ink:#fbe6dc;--muted:#c9a596;--side:#140704;--sideline:#3a160c;--sideink:#f3d2c4;--sidemuted:#c09584;--navon:#ff8a3d;--navonink:#1c0b07;--navicon:#6e1a0a;--logo:#6e1a0a;--logoink:#ffd166;--logoline:#ff8a3d;
          --surface:#fdf1ea;--sink:#2d120a;--smuted:#7a4f40;--sline:#f0d3c4;--strack:#f7e2d6;--kicon:#e8541e;--accent:#e8541e;--ring:#e8541e;--btn:#6e1a0a;--btnink:#ffe9dc;--btnline:#ff8a3d;--ghostink:#fbe6dc;--ghostline:#ff8a3d;
          --herobg:linear-gradient(135deg,#8a2410,#6e1a0a);--heroline:#ff8a3d;--heroink:#ffd166;--herotext:#ffe9dc;--herokey:#ffb184;--herobar:rgba(255,209,102,.28);--herobarhi:#ffd166;--title:#ff7a2f;--ptitle:#6e1a0a;--field:#ffffff;--fieldink:#2d120a;--fieldline:#f0d3c4}
        /* Infinito (default), the colors of Fortnite Infinite: near-black background, dark glass cards with a thin light
           border, Anton titles in capitals, pill buttons, rarity gradients, and each main tab in its own color (--sec:
           Home cyan, Chests gold, Eliminations red, Infinite violet, Sprites lilac, Map green), which lights its menu
           item, its buttons and the glow at the top. Its own rules are at the end of this sheet. */
        :root[data-accent="infinito"]{--sec:#35D0FF;--sec2:#8B5CFF;--secink:#06131f}
        :root[data-accent="infinito"][data-sec="report"]{--sec:#FFC53D;--sec2:#FF8A1F;--secink:#1a0f00}
        :root[data-accent="infinito"][data-sec="kills"]{--sec:#FF4D6D;--sec2:#ff8fa3;--secink:#2a0710}
        :root[data-accent="infinito"][data-sec="infinite"]{--sec:#8B5CFF;--sec2:#35D0FF;--secink:#ffffff}
        :root[data-accent="infinito"][data-sec="sprites"]{--sec:#D46BFF;--sec2:#9a2fe0;--secink:#ffffff}
        :root[data-accent="infinito"][data-sec="map"]{--sec:#2FD08A;--sec2:#159a63;--secink:#03200f}
        :root[data-accent="infinito"]{--bg:#07090d;--bgimg:radial-gradient(1100px 440px at 55% -170px,color-mix(in srgb,var(--sec) 17%,transparent) 0,transparent 70%);--ink:#ffffff;--muted:rgba(255,255,255,.6);
          --side:#090c12;--sideline:rgba(255,255,255,.07);--sideink:rgba(255,255,255,.72);--sidemuted:rgba(255,255,255,.45);--navon:rgba(255,255,255,.07);--navonink:#ffffff;--navicon:var(--sec);--logo:linear-gradient(135deg,#35D0FF,#8B5CFF);--logoink:#ffffff;--logoline:transparent;
          --surface:#0f131b;--sink:#ffffff;--smuted:rgba(255,255,255,.6);--sline:rgba(255,255,255,.08);--strack:rgba(255,255,255,.08);--sdash:solid;--kicon:var(--sec);--accent:var(--sec);--ring:var(--sec);
          --btn:linear-gradient(90deg,var(--sec),var(--sec2));--btnink:var(--secink);--btnline:transparent;--ghost:rgba(255,255,255,.05);--ghostink:#ffffff;--ghostline:rgba(255,255,255,.12);
          --herobg:radial-gradient(60% 130% at 0 0,rgba(255,77,109,.2) 0,transparent 60%),linear-gradient(180deg,rgba(255,255,255,.06),rgba(255,255,255,.02));--heroline:rgba(255,255,255,.09);--heroink:#ffffff;--herotext:rgba(255,255,255,.7);--herokey:#FF4D6D;--herobar:rgba(255,77,109,.26);--herobarhi:#FF4D6D;--herostrong:#ff8fa3;
          --title:#ffffff;--ptitle:#ffffff;--tfont:Anton,Impact,"Segoe UI",sans-serif;--tweight:400;--tstyle:normal;--ttrans:uppercase;--tsize:40px;--psize:20px;--nstyle:normal;
          --field:rgba(255,255,255,.05);--fieldink:#ffffff;--fieldline:rgba(255,255,255,.14);--optbg:#121926;--optink:#ffffff;
          --ok:#3ddc84;--warnc:#f5a623;--err:#ff5d5d;--tre:#c27bff;--info:#3aa0ff;--team:#2fd08a;--warn:#ff5d5d;--glass:none;--shadow:0 20px 60px rgba(0,0,0,.45);
          --r-rare:#3aa0ff;--r-rare-f:#7cc4ff;--r-rare-t:#1c63b8;--r-epic:#b34dff;--r-epic-f:#d49bff;--r-epic-t:#7a1fc4;
          --r-legendary:#f5a623;--r-legendary-f:#ffd070;--r-legendary-t:#c47a10;--r-mythic:#ff4d4d;--r-mythic-f:#ff8f8f;--r-mythic-t:#c41f1f}
        *{box-sizing:border-box}
        html,body{height:100%}
        body{margin:0;background:var(--bg);background-image:var(--bgimg);background-attachment:fixed;color:var(--ink);font:15px/1.5 "Segoe UI",system-ui,sans-serif}
        .ic{display:inline-block;flex:none;width:18px;height:18px}
        .num{font-family:Bahnschrift,"Segoe UI",sans-serif;font-stretch:75%;font-variant-numeric:tabular-nums;font-style:var(--nstyle)}
        .ttl{font-family:var(--tfont);font-weight:var(--tweight);font-style:var(--tstyle);text-transform:var(--ttrans)}
        .hidden{display:none!important}
        /* ---- Shell: side bar + content ---- */
        #shell{display:flex;min-height:100vh}
        #side{width:204px;flex:none;display:flex;flex-direction:column;gap:4px;padding:22px 16px 18px;background:var(--side);border-right:1px solid var(--sideline);position:sticky;top:0;height:100vh}
        .brand{display:flex;align-items:center;gap:11px;padding:0 6px 20px}
        .brand .logo{width:40px;height:40px;border-radius:11px;display:grid;place-items:center;background:var(--logo);color:var(--logoink);border:1.5px solid var(--logoline);flex:none}
        .brand .logo .ic{width:23px;height:23px}
        .brand b{display:block;font-size:20px;line-height:1.05;color:var(--title)}
        .brand .wm{font:400 22px/1 Anton,Impact,"Segoe UI",sans-serif;letter-spacing:.02em;text-transform:uppercase;margin-bottom:3px}.brand .wm span{color:var(--accent)}
        .navsep{font:800 10.5px "Segoe UI",system-ui,sans-serif;letter-spacing:.18em;text-transform:uppercase;color:var(--sidemuted);padding:12px 12px 4px}
        .brand small{color:var(--sidemuted);font-size:12px}
        .navi{display:flex;align-items:center;gap:12px;width:100%;padding:10px 12px;border:0;border-radius:10px;background:transparent;color:var(--sideink);font:600 14.5px "Segoe UI",system-ui,sans-serif;cursor:pointer;text-align:left}
        :root[data-accent="arena"] .navi{font-family:Bahnschrift,"Segoe UI";font-style:italic;text-transform:uppercase;letter-spacing:.03em}
        .navi:hover{background:color-mix(in srgb,var(--sideink) 10%,transparent)}
        .navi.on{background:var(--navon);color:var(--navonink)}.navi.on .ic{color:var(--navicon)}
        .navi:focus-visible{outline:2px solid var(--accent);outline-offset:2px}
        .sfoot{margin-top:auto;display:flex;flex-direction:column;gap:10px;padding-top:14px}
        .status{display:flex;align-items:center;gap:9px;font-size:13.5px;font-weight:600;padding:10px 12px;border-radius:10px;background:color-mix(in srgb,var(--sideink) 9%,transparent);color:var(--sideink)}
        .status i{width:9px;height:9px;border-radius:50%;flex:none;background:#3fbf6f;box-shadow:0 0 0 4px rgba(63,191,111,.18)}
        .status.live i{background:#ff3b30;box-shadow:0 0 0 4px rgba(255,59,48,.2)}.status.busy i{background:#e0a526;box-shadow:0 0 0 4px rgba(224,165,38,.2)}.status.warn i{background:#c8412f;box-shadow:0 0 0 4px rgba(200,65,47,.2)}
        .acct{font-size:12.5px;color:var(--sidemuted);padding:0 6px}
        .acct select{width:100%;margin-top:4px;min-height:34px;font-size:13px}
        .sbtn{display:flex;align-items:center;gap:8px;padding:8px 10px;border:1px solid var(--sideline);border-radius:9px;background:transparent;color:var(--sidemuted);font:600 13px "Segoe UI",system-ui,sans-serif;cursor:pointer}
        .sbtn:hover{color:var(--err);border-color:var(--err)}.sbtn .ic{width:16px;height:16px}
        #scroll{flex:1;min-width:0}
        /* Large screens: the content keeps a comfortable width and sits in the middle of the space next to the side bar. */
        main{display:grid;grid-template-columns:minmax(0,1fr);gap:18px;padding:24px 24px 32px;max-width:1320px;margin:0 auto}
        @media (min-width:1600px){main{max-width:1400px;padding-top:36px}main.home{grid-template-columns:minmax(0,1fr) 340px}.hero .v{font-size:88px}}
        @media (min-width:2200px){main{max-width:1560px;padding-top:48px}body{font-size:16px}}
        main.home{grid-template-columns:minmax(0,1fr) 292px}
        #app{display:flex;flex-direction:column;gap:18px;min-width:0}
        #reportPane{grid-column:1/-1}
        #rep{width:100%;min-height:400px;border:0;display:block;background:transparent;overflow:hidden;border-radius:12px}
        @media (max-width:1100px){main.home{grid-template-columns:minmax(0,1fr)}#activityPane{position:static;max-height:420px}}
        @media (max-width:760px){#side{width:68px;padding:18px 10px}#side .brand div,.navi span,.navsep,.sfoot .acct,.status span,.sbtn span{display:none}.brand{padding:0 0 18px;justify-content:center}.navi{justify-content:center;padding:10px}.status{justify-content:center}main{padding:20px 16px}}
        /* ---- Page header ---- */
        .top{display:flex;justify-content:space-between;align-items:flex-end;gap:14px;flex-wrap:wrap}
        .top h1{margin:0;font-size:var(--tsize);line-height:1.05;color:var(--title)}
        .top .sub{font-size:13.5px;color:var(--muted);margin-top:4px}
        .btnrow{display:flex;gap:10px;flex-wrap:wrap}
        h2.sec{margin:6px 0 -6px;font-size:calc(var(--psize) + 4px);color:var(--title);line-height:1.2}
        /* ---- Buttons and fields ---- */
        button.b{display:inline-flex;align-items:center;gap:8px;min-height:40px;padding:8px 16px;border-radius:10px;border:1px solid var(--ghostline);background:var(--ghost);color:var(--ghostink);font:600 14px "Segoe UI",system-ui,sans-serif;cursor:pointer}
        .panel button.b,.card button.b,dialog button.b{border-color:var(--sline);background:transparent;color:var(--sink)}
        button.b:hover{filter:brightness(1.08)}
        button.b.main,.panel button.b.main,.card button.b.main,dialog button.b.main{background:var(--btn);color:var(--btnink);border-color:var(--btnline);font-weight:700}
        :root[data-accent="arena"] button.b.main{font-family:Bahnschrift,"Segoe UI";font-style:italic;text-transform:uppercase}
        button.b.danger,.card button.b.danger{border-color:var(--err);color:var(--err);background:transparent}
        button.b .ic{width:17px;height:17px}
        select,input[type=text],input[type=number]{min-height:40px;padding:6px 10px;border-radius:8px;border:1px solid var(--fieldline);background:var(--field);color:var(--fieldink);font:15px "Segoe UI",system-ui,sans-serif}
        select option{background:var(--optbg);color:var(--optink)}
        input[type=text]{width:min(520px,100%)}
        .switch{position:relative;display:inline-block;width:52px;height:30px;flex:none;vertical-align:middle}
        .switch input{opacity:0;width:100%;height:100%;margin:0;cursor:pointer;position:absolute;z-index:1}
        .switch span{position:absolute;inset:0;border-radius:15px;background:var(--strack);transition:background .15s}
        .switch span:after{content:"";position:absolute;top:3px;left:3px;width:24px;height:24px;border-radius:50%;background:#fff;box-shadow:0 1px 3px rgba(0,0,0,.25);transition:transform .15s}
        .switch input:checked+span{background:var(--team)}.switch input:checked+span:after{transform:translateX(22px)}
        .switch input:focus-visible+span{outline:3px solid var(--accent)}
        .badge{display:inline-block;margin-left:6px;padding:0 7px;border-radius:999px;background:transparent;border:1px solid color-mix(in srgb,var(--warn) 60%,transparent);color:var(--warn);font:700 11px/1.55 "Segoe UI",system-ui,sans-serif;vertical-align:1px;cursor:help;text-transform:none;letter-spacing:0;white-space:nowrap}
        .perfbadge{display:inline-block;margin-left:6px;padding:1px 8px;border-radius:999px;background:var(--team);color:#fff;font-size:12px;font-weight:700;vertical-align:1px}
        /* ---- Panels ---- */
        .card,.panel,.kpi,.goal{background:var(--surface);color:var(--sink);border:1px solid var(--sline);border-radius:14px;backdrop-filter:var(--glass)}
        .card{padding:16px 18px}
        .row{display:flex;align-items:center;justify-content:space-between;gap:16px;padding:12px 0;border-bottom:1px solid var(--sline)}
        .row:last-child{border-bottom:none}
        .row .t{font-weight:600}.row .h{font-size:13px;color:var(--smuted);margin-top:2px}
        .actions{display:flex;flex-wrap:wrap;gap:8px}
        .note{font-size:13px;color:var(--smuted)}
        .path{font:13px Consolas,monospace;word-break:break-all;background:var(--strack);padding:6px 8px;border-radius:6px;display:block;margin:6px 0}
        .spintro{margin:0 0 14px;color:var(--muted);font-size:13.5px}
        .kpis.kikpis{grid-template-columns:repeat(3,minmax(0,1fr))}@media (max-width:760px){.kpis.kikpis{grid-template-columns:repeat(2,minmax(0,1fr))}}
        .kikpis .kpi .k span{white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
        .lvcard{padding:16px 18px;margin-bottom:16px}.lvcard.off{display:flex;gap:14px;align-items:center}.lvcard.off p{margin:3px 0 0;color:var(--smuted);font-size:13px}.lvcard.off>div{flex:1}
        .lvi{width:38px;height:38px;border-radius:50%;display:grid;place-items:center;background:color-mix(in srgb,var(--accent) 18%,transparent);color:var(--accent);flex:none}.lvi .ic{width:20px;height:20px}
        .lvhead{display:flex;align-items:center;gap:10px}.lvhead>span:nth-child(3){flex:1}.lvs{font-size:12.5px;color:var(--smuted)}
        .lvdot{width:12px;height:12px;border-radius:50%;background:#ff3b30;box-shadow:0 0 0 4px color-mix(in srgb,#ff3b30 25%,transparent);flex:none;animation:lvp 1.6s infinite}@keyframes lvp{50%{opacity:.45}}
        .lvnums{display:flex;gap:28px;align-items:flex-end;margin-top:14px;flex-wrap:wrap}.lvnums>div{display:flex;flex-direction:column}.lvnums b{font-size:40px;line-height:1}.lvnums b.acc{color:var(--accent)}.lvnums span{font-size:12px;color:var(--smuted)}
        .lvmvp{margin-left:auto;padding:8px 12px;border-radius:10px;background:var(--strack)}.lvmvp b{font-size:16px !important;line-height:1.3 !important}.lvmvp .tag{align-self:flex-start;font-size:11px;font-weight:800;color:#14161f;background:var(--accent);padding:1px 6px;border-radius:4px}
        .lvgoals{display:grid;grid-template-columns:repeat(auto-fit,minmax(220px,1fr));gap:10px 22px;margin-top:14px}.lvg>div{display:flex;justify-content:space-between;font-size:13px;margin-bottom:4px}.lvg b.ok{color:var(--team)}.lvg .spk{display:block;height:8px}
        .lvrt{margin:16px 0 4px;font-size:14px}.lvcard .lvhide{margin-top:12px;border-top:1px solid var(--sline)}.lvhid{font-size:11px;color:var(--smuted);border:1px solid var(--sline);border-radius:999px;padding:0 7px}
        .ktabs{margin:0 0 18px;width:max-content;max-width:100%;flex-wrap:wrap;background:var(--surface);color:var(--sink);border:1px solid var(--sline);padding:4px;border-radius:12px}.ktabs button{padding:7px 14px;font-size:13.5px}.ktdot{display:inline-block;width:8px;height:8px;border-radius:50%;background:#ff3b30;margin-right:6px;vertical-align:1px}
        .kpis.kikpis.k4{grid-template-columns:repeat(4,minmax(0,1fr))}@media (max-width:980px){.kpis.kikpis.k4{grid-template-columns:repeat(2,minmax(0,1fr))}}
        .kup{color:var(--team);font-weight:700}.kdown{color:#c8412f;font-weight:700}
        .kchart{padding:16px 18px 10px}.kbars{display:flex;align-items:flex-end;gap:4px;height:130px}.kb{flex:1;height:100%;display:flex;flex-direction:column;justify-content:flex-end;align-items:center;position:relative}
        .kb i{display:block;width:100%;border-radius:4px 4px 1px 1px;background:color-mix(in srgb,var(--accent) 55%,transparent)}.kb.today i{background:var(--accent)}.kb b{order:-1;font-size:10.5px;color:var(--smuted);margin-bottom:2px}
        .kaxis{display:flex;justify-content:space-between;font-size:12px;color:var(--smuted);margin-top:6px}
        .kmrow{cursor:pointer}.kmrow:hover td{background:var(--strack)}.kwin{color:#b9821c;font-weight:700}
        .kitot{position:relative}.kiedit{position:absolute;top:10px;right:10px;width:30px;height:30px;border-radius:8px;border:0;background:transparent;color:var(--smuted);cursor:pointer;display:grid;place-items:center}.kiedit:hover{background:var(--strack);color:var(--sink)}.kitot .k{padding-right:30px}
        .kig .spkl{padding-left:0;margin-left:0}.kirank .kim .spk{display:block}
        .kisec{display:flex;align-items:center;gap:9px;margin:26px 0 12px;font-size:17px}.kisec .ic{width:20px;height:20px;color:var(--accent)}.kisec small{font-size:12.5px;font-weight:400;color:var(--muted)}
        .kidet{display:grid;grid-template-columns:repeat(auto-fill,minmax(260px,1fr));gap:22px 34px;padding:18px 20px}
        .kig h4{margin:0;font-size:14px}.kig .kis{font-size:12px;color:var(--smuted);margin-top:2px}.kig .spkl{margin-top:8px;padding-top:8px}
        .kirank{padding:14px 16px;overflow-x:auto}.kirbar{display:flex;flex-wrap:wrap;gap:8px;align-items:center;margin-bottom:10px}.kirbar>span{flex:1}
        .kirank table{width:100%;border-collapse:collapse;font-size:13.5px}.kirank th{text-align:left;font-size:11.5px;text-transform:uppercase;letter-spacing:.04em;color:var(--smuted);padding:6px 8px;white-space:nowrap}
        .kirank td{padding:8px;border-top:1px solid var(--sline)}.kirank .r{text-align:right}.kirank th.on,.kirank td.on{color:var(--sink);font-weight:700}.kirank td.on{font-size:16px}
        .kirank tr.me td{background:color-mix(in srgb,var(--accent) 10%,transparent)}.kirank .kim{width:140px}.kirank .rank svg{width:22px;height:22px;vertical-align:middle}
        /* Fortnite Infinite: the run, the track, the runs; the sprite collection. */
        .infnow{display:flex;align-items:center;gap:18px}.infnow .infbig{font-size:64px;line-height:1;font-weight:700}.infnow .infbig.off{opacity:.35}
        .kikpis.infk{grid-template-columns:repeat(auto-fit,minmax(170px,1fr))}
        .kikpis.infk.k6{grid-template-columns:repeat(3,minmax(0,1fr))}.kikpis.infk.k7{grid-template-columns:repeat(4,minmax(0,1fr))}
        @media (max-width:760px){.kikpis.infk.k6,.kikpis.infk.k7{grid-template-columns:repeat(2,minmax(0,1fr))}}
        .infn{display:flex;align-items:baseline;gap:8px;padding-right:34px}.infn b{font-size:36px;font-weight:700;line-height:1.1}.infn span,.infnext{font-size:12.5px;color:var(--smuted)}
        .inftrack .bar{height:10px;margin:10px 0 8px}.infseg{display:grid;grid-template-columns:repeat(10,minmax(0,1fr));gap:4px;margin:10px 0 4px}.infseg i{height:10px;border-radius:3px;background:var(--strack)}.infseg i.ok{background:var(--team)}.infedit{margin-top:10px}.infedit .b svg{width:15px;height:15px;vertical-align:-3px;margin-right:6px}
        .infrun .tag,.colc .tag{display:inline-block;vertical-align:2px;margin-left:6px;font-size:10.5px;font-weight:800;text-transform:uppercase;letter-spacing:.04em;padding:1px 6px;border-radius:4px;background:var(--strack);color:var(--sink)}
        .infrun .s{font-size:12.5px;color:var(--smuted);margin-top:4px}.infrun .note{margin-left:4px}
        .inftrack ol{list-style:none;margin:12px 0 0;padding:0;display:grid;grid-template-columns:repeat(auto-fill,minmax(150px,1fr));gap:6px 12px;font-size:13px}
        .inftrack li{display:flex;gap:6px;align-items:baseline;color:var(--smuted)}.inftrack li b{min-width:30px;text-align:right}.inftrack li.ok{color:var(--sink)}.inftrack li.ok b{color:var(--team)}
        .infruns{display:flex;flex-direction:column;gap:10px}.infrun{display:grid;grid-template-columns:auto 1fr;gap:4px 16px;align-items:center}
        .infrun .infw{font-size:30px;font-weight:700;text-align:center;min-width:60px}.infrun .infm{display:flex;flex-wrap:wrap;gap:5px;margin-top:6px}
        .infrun .infm span{font-size:12px;padding:2px 8px;border-radius:999px;background:var(--strack);color:var(--sink)}.infrun .infm span.w{background:var(--accent);color:#fff}
        /* The collection book (Elementals tab): its header, filters, cards by rarity (--rc) and the variant tiles. */
        .colhead{display:grid;gap:14px;margin-bottom:12px}.colkick{font-size:11.5px;font-weight:800;text-transform:uppercase;letter-spacing:.08em;color:var(--accent)}
        .colhead p{margin:4px 0 0;color:var(--smuted);font-size:13px;max-width:760px}.colh1{display:flex;gap:18px;align-items:flex-start;justify-content:space-between}
        .colpct{text-align:right;flex:none}.colpct b{display:block;font-size:44px;line-height:1;font-weight:700}.colpct span{font-size:12px;color:var(--smuted)}.colhead .bar{height:10px}
        .colnums{display:flex;flex-wrap:wrap;gap:8px 28px}.colnums div{display:flex;align-items:baseline;gap:6px}.colnums b{font-size:26px;line-height:1}.colnums span{font-size:12.5px;color:var(--smuted)}
        .colrar,.colact,.colfil{display:flex;flex-wrap:wrap;gap:8px}.colfil{gap:6px;margin:0 0 6px;align-items:center}.colfil .sep{width:1px;height:20px;background:var(--sline);margin:0 4px}
        .colrar button,.colfil button{font:600 12.5px "Segoe UI",system-ui,sans-serif;display:inline-flex;gap:8px;align-items:center;padding:5px 12px;border-radius:999px;cursor:pointer}
        .colrar button{font-weight:700;border:1px solid color-mix(in srgb,var(--rc) 55%,transparent);background:color-mix(in srgb,var(--rc) 12%,transparent);color:var(--sink)}.colrar button b{color:var(--rc)}
        .colrar button.on{background:var(--rc);border-color:var(--rc);color:#fff}.colrar button.on b{color:#fff}
        .colfil button{border:1px solid var(--sline);background:transparent;color:var(--smuted)}.colfil button.on{background:var(--accent);border-color:var(--accent);color:#fff}
        .colact .b .ic{width:15px;height:15px;vertical-align:-3px;margin-right:4px}
        .colgrp{display:flex;align-items:center;gap:10px;margin:20px 0 10px;font-size:13px;font-weight:800;text-transform:uppercase;letter-spacing:.06em;color:var(--rc)}
        .colgrp::after{content:"";flex:1;height:1px;background:color-mix(in srgb,var(--rc) 40%,transparent)}.colgrp span{color:var(--smuted);font-weight:600;letter-spacing:0}
        /* Every card of the book has the same size: same row height (grid-auto-rows), a header of fixed height, a tile
           area of fixed height (4 × 2 square cells) and the buttons at the bottom; the ability is behind the (i). */
        .spgrid.colgrid{grid-auto-rows:1fr;grid-template-columns:repeat(auto-fill,minmax(310px,1fr))}
        .colc{position:relative;border-top:3px solid var(--rc)}
        .colct{display:flex;gap:10px;align-items:center;min-height:64px}.colcn{flex:1;min-width:0}.colcn b{font-size:15.5px;display:block;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
        .colside{display:flex;flex-direction:column;align-items:flex-end;gap:2px;flex:none}.colbtns{display:flex;gap:2px}
        .colinfo{border:0;background:transparent;color:var(--smuted);cursor:pointer;padding:5px;border-radius:8px;display:grid;place-items:center}.colinfo .ic{width:18px;height:18px}.colinfo:hover,.colinfo:focus-visible{background:var(--strack);color:var(--sink)}
        .colpop{display:none;position:absolute;z-index:5;top:74px;left:12px;right:12px;padding:12px 14px;border-radius:12px;background:var(--optbg);color:var(--optink);border:1px solid var(--sline);box-shadow:0 14px 40px rgba(0,0,0,.35);font-size:13px;line-height:1.45}
        .colpop b{display:block;font-size:11px;text-transform:uppercase;letter-spacing:.06em;color:var(--rc);margin-bottom:2px}.colpop p{margin:0}.colpop p+b{margin-top:8px}
        .colinfo:hover~.colpop,.colinfo:focus~.colpop,.colpop:hover{display:block}
        .coltags{display:flex;flex-wrap:wrap;gap:4px;margin-top:4px}.coltags span{font-size:10.5px;font-weight:800;text-transform:uppercase;letter-spacing:.04em;padding:1px 6px;border-radius:4px;background:var(--strack);color:var(--sink)}.coltags span.r{background:var(--rc);color:#fff}.coltags span.nw,:root[data-accent="infinito"] .coltags span.nw{background:#f5d90a;color:#15161a}.colq{display:grid;place-items:center;font-family:var(--font-display);font-size:30px;color:rgba(255,255,255,.55)}
        .colvb .q{position:absolute;inset:0;display:grid;place-items:center;font-family:var(--font-display);font-size:30px;color:rgba(255,255,255,.28)}.colsn{margin:8px 0 0;font-size:12.5px;color:var(--smuted)}
        .colwides{display:grid;gap:14px;margin-bottom:14px}.colvar{background-image:linear-gradient(115deg,rgba(255,154,213,.09),rgba(154,208,255,.09) 50%,rgba(185,255,207,.07));box-shadow:inset 0 0 0 1px rgba(170,205,255,.35)}
        .colvw{display:grid;grid-template-columns:repeat(auto-fill,minmax(92px,1fr));gap:8px;margin:12px 0 2px}.colvw .colvt{aspect-ratio:1}.colvw .colvb img{width:80%;height:80%;top:42%}.colvw .colvb .n{font-size:9.5px;letter-spacing:.01em;padding:12px 3px 4px}
        .coltags span.lv,:root[data-accent="infinito"] .coltags span.lv{background:rgba(224,90,78,.22);color:#ffb3aa}
        .colcount{font-size:13px;color:var(--smuted);white-space:nowrap}.colcount b{font-size:20px;color:var(--sink)}
        .colwish{border:0;background:transparent;color:var(--smuted);cursor:pointer;padding:5px;border-radius:8px;display:grid;place-items:center}.colwish .ic{width:18px;height:18px}.colwish.on{color:#e0a800}.colwish.on .ic{fill:currentColor}.colwish:hover{background:var(--strack)}
        /* The looks, like items in the game's locker: rarity gradient, picture in the middle, name on a dark band. The
           area is always 4 × 2 cells: 1–2 looks take 2 × 2 cells each, 3–4 looks 1 × 2 (portrait), 5–8 looks 1 cell. */
        .colvs{display:grid;gap:8px;margin:12px 0 10px;aspect-ratio:2/1;grid-template-columns:repeat(4,minmax(0,1fr));grid-template-rows:repeat(2,minmax(0,1fr))}
        .colvs.n2{grid-template-columns:repeat(2,minmax(0,1fr));grid-template-rows:minmax(0,1fr)}.colvs.n4{grid-template-rows:minmax(0,1fr)}
        .colvt{position:relative;min-width:0;min-height:0}
        .colvb{position:relative;width:100%;height:100%;display:block;padding:0;border-radius:10px;overflow:hidden;cursor:pointer;color:#fff;font:700 11px "Segoe UI",system-ui,sans-serif;
          border:1.5px dashed color-mix(in srgb,var(--rc) 45%,transparent);background:radial-gradient(circle at 50% 38%,color-mix(in srgb,var(--rc) 16%,transparent),color-mix(in srgb,var(--rc) 5%,transparent))}
        .colvb img{position:absolute;left:50%;top:44%;transform:translate(-50%,-50%);width:74%;height:74%;object-fit:contain;opacity:.4;transition:opacity .15s,transform .15s}
        .colvs.n8 .colvb img{width:80%;height:80%;top:42%}.colvb:hover img{opacity:.75}
        .colvb .n{position:absolute;left:0;right:0;bottom:0;display:flex;gap:3px;align-items:center;justify-content:center;padding:14px 4px 5px;background:linear-gradient(180deg,transparent,rgba(5,8,12,.78) 55%);text-transform:uppercase;letter-spacing:.03em;line-height:1.15;text-align:center}
        .colvb .n span{overflow:hidden;text-overflow:ellipsis;white-space:nowrap}.colvb .n .ic{width:11px;height:11px;flex:none}.colvs.n8 .colvb .n{font-size:9.5px;letter-spacing:.01em;padding:12px 3px 4px}
        .colvs.n2 .colvb .n{font-size:12.5px;padding:18px 6px 7px}.colvs.n4 .colvb .n{font-size:9.5px;letter-spacing:0;gap:2px;padding:14px 2px 5px}.colvs.n4 .colvb .n .ic{width:9px;height:9px}
        .colvt.got .colvb{border:1.5px solid var(--rc);background:radial-gradient(circle at 50% 35%,var(--rf),var(--rt) 78%)}.colvt.got .colvb img{opacity:1}
        .colvt.got .colvb:hover img{transform:translate(-50%,-50%) scale(1.05)}
        .colvt.mst .colvb{border:2px solid #ffd070;box-shadow:0 0 0 1px rgba(255,208,112,.35),0 0 18px rgba(255,190,60,.35)}
        .colvb[aria-disabled=true]{cursor:default}.colvb:focus-visible{outline:2px solid var(--accent);outline-offset:2px}
        .colcr{position:absolute;top:3px;right:3px;width:22px;height:22px;border-radius:7px;border:0;display:grid;place-items:center;background:rgba(5,8,12,.35);color:#fff;opacity:.55;cursor:pointer;z-index:1}
        .colcr .ic{width:13px;height:13px}.colcr:hover{opacity:1;background:rgba(5,8,12,.6)}.colvt.mst .colcr{opacity:1;color:#ffd070;background:rgba(5,8,12,.5)}.colvt.mst .colcr .ic{fill:#ffd070}
        .colcar{position:absolute;top:4px;left:4px;min-width:16px;height:16px;padding:0 4px;border-radius:8px;font-size:10px;font-weight:800;line-height:16px;text-align:center;background:rgba(5,8,12,.55);color:#fff;cursor:help;z-index:1}
        .colvt.soon .colvb{border-style:dotted;cursor:default}.colvt.soon .colvb img{filter:grayscale(1) blur(1px);opacity:.28}.colc.soon .spi img{filter:grayscale(1) blur(1px);opacity:.35}
        .colvt.soon .colvb .lk{position:absolute;top:5px;right:5px;color:rgba(255,255,255,.7)}.colvt.soon .colvb .lk .ic{width:13px;height:13px}
        /* One segment per look: collected (rarity), mastered (gold), missing (track). */
        .colseg{display:flex;gap:3px;margin-top:auto}.colhseg{margin:0;gap:3px}.colhseg i{height:10px;border-radius:2px}.colhseg i.got{background:linear-gradient(180deg,var(--rf),var(--rc))}.colseg i{flex:1;height:6px;border-radius:3px;background:var(--strack)}.colseg i.got{background:var(--rc)}.colseg i.mst{background:linear-gradient(90deg,#ffd070,#f5a623)}
        .colcal{margin-top:20px}.colcalr{display:grid;grid-template-columns:repeat(auto-fit,minmax(260px,1fr));gap:10px;margin-top:10px}.colcalr div{padding:10px 12px;border-radius:10px;background:var(--strack)}.colcalr b{display:block;font-size:13px;margin-bottom:2px}.colcalr span{display:block;font-size:12.5px;color:var(--smuted);margin-top:2px}.colcalr span i{font-style:normal;font-weight:700;color:var(--sink)}.colcalr div.soon{outline:1px dashed color-mix(in srgb,var(--smuted) 35%,transparent)}
        .colmk{display:flex;gap:6px;flex-wrap:wrap;margin-top:10px}
        .colmk button{font:600 12.5px "Segoe UI",system-ui,sans-serif;padding:5px 10px;border-radius:8px;border:1px solid var(--sline);background:transparent;color:var(--smuted);cursor:pointer}
        .colmk button.on{background:var(--accent);border-color:var(--accent);color:#fff}.homeinf{cursor:pointer}.homeinf:hover{outline:1px solid var(--accent)}.colmk button .ic{width:13px;height:13px;vertical-align:-2px;margin-right:3px}
        .spgrid{display:grid;grid-template-columns:repeat(auto-fill,minmax(290px,1fr));grid-auto-rows:1fr;gap:14px;align-items:stretch}.spc{display:flex;flex-direction:column}.spc .spkl{margin-top:auto}.spc .spm{margin-bottom:12px}.spkl li.z{opacity:.5}
        .spc .sph{display:flex;gap:10px;align-items:center}.spc .sph b{font-size:15.5px}
        .spi{width:34px;height:34px;border-radius:50%;display:grid;place-items:center;background:color-mix(in srgb,var(--accent) 18%,transparent);color:var(--accent);flex:none}.spi .ic{width:20px;height:20px}
        .spi.pic{width:64px;height:64px;border-radius:14px;background:color-mix(in srgb,var(--accent) 12%,transparent)}.spi img{width:60px;height:60px;object-fit:contain}
        .spv span{display:inline-flex;align-items:center;gap:4px}.spv img{width:22px;height:22px;object-fit:contain}
        .spc.none .spi{background:var(--strack);color:var(--smuted)}
        .spv{display:flex;flex-wrap:wrap;gap:4px 10px;font-size:12px;color:var(--smuted);margin-top:2px}.spv b{color:var(--sink)}
        .spn{display:flex;align-items:baseline;gap:8px;margin-top:10px}.spn .v{margin:0}
        .spf{display:grid;grid-template-columns:repeat(4,1fr);gap:6px;margin-top:12px}.spf div{display:flex;flex-direction:column}.spf b{font-size:17px}.spf span{font-size:11.5px;color:var(--smuted)}
        .spm{margin-top:8px}
        .sncard{cursor:pointer;transition:transform .12s}.sncard:hover{transform:translateY(-2px)}.sncard.on{outline:2px solid var(--accent);outline-offset:-2px}
        .sncard .snp{font-size:12px;color:var(--smuted);margin-top:2px}.sncard .tag{display:inline-block;vertical-align:2px;margin-left:4px;font-size:10.5px;font-weight:800;text-transform:uppercase;letter-spacing:.04em;padding:1px 6px;border-radius:4px;background:var(--strack);color:var(--sink)}.sncard .tag.snon{background:var(--accent);color:#14161f}.sncard .spf+.spf{margin-top:8px;padding-top:8px;border-top:1px solid var(--sline)}
        .sncard .snspr{margin-top:12px;align-items:center}.sncard .snspr img{width:26px;height:26px}.sncard .snspr .ic{width:18px;height:18px;color:var(--accent)}
        .snbar{align-items:center;gap:14px}.snbar .nb{flex:1}.snbar .b{flex:none}
        .spkl{list-style:none;margin:12px 0 0;padding:10px 0 0;border-top:1px solid var(--sline);display:grid;gap:5px;font-size:12.5px}
        .spkl li{display:grid;grid-template-columns:1fr 80px 28px;gap:8px;align-items:center}.spkl b{text-align:right}
        .spk{height:6px;background:var(--strack);border-radius:3px;overflow:hidden}.spk i{display:block;height:100%;background:var(--accent)}
        .spempty{display:flex;gap:14px;align-items:flex-start}.spempty .ic{width:34px;height:34px;color:var(--accent);flex:none}.spempty p{margin:4px 0 0;color:var(--smuted)}
        .mtl{margin-top:12px;padding-top:12px;border-top:1px solid var(--sline)}.mtl h3{margin:0 0 10px;font-size:14px}
        .mtl .trow{position:relative;margin:0 10px}
        .mtl .tspr{height:30px;margin-bottom:6px}
        .tsp{position:absolute;top:0;height:28px;border-radius:8px;background:color-mix(in srgb,var(--accent) 22%,transparent);border:1px solid color-mix(in srgb,var(--accent) 45%,transparent);display:flex;align-items:center;gap:4px;overflow:hidden;box-sizing:border-box;padding:0 4px;font-size:11.5px;white-space:nowrap;min-width:6px}
        .tsp img{width:22px;height:22px;object-fit:contain;flex:none}.tsp span{overflow:hidden;text-overflow:ellipsis}
        .mtl .tmain{height:22px}.tline{position:absolute;left:0;right:0;top:10px;height:2px;background:var(--strack)}
        .tc{position:absolute;top:4px;width:12px;height:12px;margin-left:-6px;border-radius:50%;background:var(--c,#c9a24f);box-shadow:0 0 0 2px var(--surface)}
        .tc.d{background:var(--surface);border:3px solid var(--c,#c9a24f);box-sizing:border-box}.tc.s{box-shadow:0 0 0 2px #8a5cf6}
        .mtl .tev{height:22px}
        .tt,.te{position:absolute;top:2px;margin-left:-9px;width:18px;height:18px;display:grid;place-items:center}.tt .ic,.te .ic{width:16px;height:16px}
        .tt{color:#b07cf0}.te.elim{color:#d64545}.te.knock{color:#e08a2e}.te.downed{color:#8a8a8a}.te.death{color:#5a5a5a}
        .mtl .tticks{height:16px;border-top:1px dashed var(--sline);font-size:11px;color:var(--smuted)}.tticks span{position:absolute;top:2px;transform:translateX(-50%)}
        .tleg{display:flex;flex-wrap:wrap;gap:6px 14px;margin-top:10px;font-size:12px;color:var(--smuted)}.tleg span{display:inline-flex;align-items:center;gap:5px}
        .tleg .tc,.tleg .tt,.tleg .te{position:static;margin:0}.tleg .tt,.tleg .te{width:auto;height:auto;display:inline-flex;gap:5px;color:var(--smuted)}.tleg .tt .ic{color:#b07cf0}.tleg .te.elim .ic{color:#d64545}.tleg .te.knock .ic{color:#e08a2e}.tleg .te.downed .ic{color:#8a8a8a}.tleg .te.death .ic{color:#5a5a5a}.tleg .tc{--c:#c9a24f}
        .missions{margin-top:16px;display:grid;gap:12px}
        .msh{display:flex;align-items:baseline;justify-content:space-between;gap:10px}.msh h3{margin:0;font-size:15px;display:flex;align-items:center;gap:8px}.msh h3 .ic{width:17px;height:17px;color:var(--kicon)}.msh small{color:var(--smuted)}
        .msi{display:flex;gap:12px;align-items:center}.msic{width:38px;height:38px;border-radius:10px;display:grid;place-items:center;background:color-mix(in srgb,var(--accent) 15%,transparent);color:var(--accent);flex:none}.msic .ic{width:20px;height:20px}.msic img{width:34px;height:34px;object-fit:contain}
        .msb{flex:1;min-width:0}.mst{display:flex;justify-content:space-between;gap:10px;font-size:14px}.mst b{display:inline-flex;align-items:center;gap:4px;white-space:nowrap}.mst b .ic{width:15px;height:15px;color:#2e9b5f}
        .msb .bar{margin-top:6px}.msi.done .bar i{background:#2e9b5f}.msi.done .mst span{opacity:.75}
        .bar{height:8px;background:var(--strack);border-radius:4px;overflow:hidden;margin-top:8px}.bar i{display:block;height:100%;background:var(--accent)}
        /* ---- Home: total, figures, goals ---- */
        .hero{position:relative;border-radius:16px;padding:22px 24px;display:grid;grid-template-columns:auto minmax(170px,1fr);gap:26px;align-items:end;background:var(--herobg);border:2px solid var(--heroline);color:var(--herotext);box-shadow:var(--shadow);overflow:hidden}
        :root[data-accent="noite"] .hero{border-width:1px}
        .hero .k{font-size:12px;font-weight:700;letter-spacing:.12em;text-transform:uppercase;display:flex;gap:8px;align-items:center;color:var(--herokey)}
        .hero .v{font-size:78px;font-weight:700;line-height:1;margin:10px 0 8px;color:var(--heroink)}
        .hero .d{font-size:13.5px}.hero .d b{color:var(--herostrong)}
        .spark{display:flex;align-items:flex-end;gap:5px;height:92px}
        .spark i{flex:1;border-radius:4px 4px 1px 1px;min-height:3px;background:var(--herobar)}
        .spark i.hi{background:var(--herobarhi)}
        .spark-l{display:flex;justify-content:space-between;font-size:11.5px;margin-top:6px;opacity:.85}
        .editbtn{position:absolute;top:12px;right:12px;width:34px;height:34px;padding:0;border-radius:9px;border:1px solid color-mix(in srgb,var(--heroink) 45%,transparent);background:transparent;color:var(--heroink);cursor:pointer;display:grid;place-items:center;z-index:1}
        .editbtn:hover{background:color-mix(in srgb,var(--heroink) 15%,transparent)}
        .kpis{display:grid;grid-template-columns:repeat(auto-fit,minmax(128px,1fr));gap:12px}
        .kpi .kfoot{margin-top:10px;padding-top:9px;border-top:1px solid var(--sline);display:flex;flex-direction:column;gap:6px}
        .kpi .kf{display:flex;align-items:center;gap:6px;font-size:12px;color:var(--smuted);cursor:help;min-width:0}
        .kpi .kf span{white-space:nowrap;overflow:hidden;text-overflow:ellipsis;min-width:0}
        .kpi .kf .ic{flex:none;width:13px;height:13px;color:var(--kicon)}.kpi .kf b{color:var(--sink);font-size:13px;font-weight:700}
        .kpi{padding:14px 16px;min-width:0}
        .kpi .k{font-size:12px;font-weight:600;display:flex;gap:7px;align-items:flex-start;line-height:16px;color:var(--smuted)}
        .kpi .k .ic{flex:none;width:15px;height:15px;margin-top:.5px;color:var(--kicon)}
        :root[data-accent="arena"] .kpi .k{text-transform:uppercase;font-size:11.5px;letter-spacing:.06em}
        .kpi .v{font-size:36px;font-weight:700;line-height:1.1;margin-top:6px}
        .kpi .s{font-size:12.5px;color:var(--smuted);white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
        .goals{display:grid;grid-template-columns:repeat(auto-fit,minmax(190px,1fr));gap:12px}
        /* Home, under the eliminations: the Infinite run, the last match, the achievements. */
        .hrow{display:grid;grid-template-columns:repeat(auto-fit,minmax(230px,1fr));gap:12px}
        .hlast .hlv{display:flex;flex-direction:column;gap:2px;margin-top:4px}.hlast .hlv .v{white-space:nowrap}
        .hlast .v .o{font-family:"Segoe UI",system-ui,sans-serif;font-weight:700;font-size:.42em;vertical-align:.95em;margin-left:1px}
        .hlast .hlm{font-weight:600;font-size:14px;line-height:1.3}
        .hlast .hlt{display:flex;flex-wrap:wrap;gap:6px;margin-top:7px}.hlast .hlt span{font-size:12px;font-weight:700;padding:2px 9px;border-radius:999px;background:color-mix(in srgb,var(--sink) 8%,transparent);color:var(--sink)}
        /* Shortcuts to the sections of a long tab (Eliminations > Analysis). */
        .jump{display:flex;flex-wrap:wrap;gap:8px}.jump button{padding:6px 14px;border-radius:999px;border:1px solid var(--sline);background:transparent;color:var(--smuted);font:600 13px "Segoe UI",system-ui,sans-serif;cursor:pointer}
        /* Chests > Statistics: the chests per sprite and per vehicle, under the report. */
        #extraPane{grid-column:1/-1;display:flex;flex-direction:column;gap:14px}#extraPane .kisec{margin:10px 0 0;font-size:24px;color:var(--title)}#extraPane .kisec small{font-family:"Segoe UI",system-ui,sans-serif;text-transform:none;letter-spacing:0;font-style:normal}
        .goal{padding:14px;display:flex;gap:13px;align-items:center;min-width:0}
        .goal>div:last-child{min-width:0}
        .ring{width:56px;height:56px;flex:none;position:relative;color:var(--sink)}
        .ring>svg{width:56px;height:56px;transform:rotate(-90deg)}
        .ring circle.bg{stroke:var(--strack)}.ring circle.fg{stroke:var(--ring)}.goal.done .ring circle.fg{stroke:var(--team)}
        .ring span{position:absolute;inset:0;display:grid;place-items:center;font-size:13px;font-weight:700}
        .ring span .ic{width:20px;height:20px;color:var(--team)}
        .goal .t{font-weight:700;font-size:13px;white-space:nowrap}
        .goal .v{font-size:23px;font-weight:700;line-height:1.2;white-space:nowrap}
        .goal .s{font-size:12.5px;color:var(--smuted);white-space:nowrap}
        .goal .ach{display:flex;gap:5px;margin-top:4px}
        .goal .ach i{width:22px;height:22px;border-radius:50%;display:grid;place-items:center;background:color-mix(in srgb,var(--ring) 18%,transparent);color:var(--ring)}
        .goal .ach .ic{width:13px;height:13px}
        /* ---- Activity ---- */
        #activityPane{position:sticky;top:20px;align-self:start;padding:16px 18px;max-height:calc(100vh - 40px);display:flex;flex-direction:column}
        body.windowed #activityPane{max-height:calc(100vh - 74px)}
        #activityPane h3{margin:0 0 4px;display:flex;justify-content:space-between;align-items:baseline;font-size:var(--psize);color:var(--ptitle)}
        #activityPane h3 small{font:600 12px "Segoe UI",system-ui,sans-serif;color:var(--smuted);text-transform:none;font-style:normal}
        .log{overflow:auto;min-height:0;margin:0 -6px;padding:0 6px}
        .feed{list-style:none;margin:0;padding:0}
        .feed>li{display:grid;grid-template-columns:30px minmax(0,1fr) auto;gap:10px;padding:11px 0}
        .feed>li+li{border-top:1px var(--sdash) var(--sline)}
        .feed .fi{width:30px;height:30px;border-radius:9px;display:grid;place-items:center;background:color-mix(in srgb,var(--smuted) 14%,transparent);color:var(--smuted)}
        .feed .fi .ic{width:16px;height:16px}
        .feed .ft{font-size:13.5px;font-weight:600;line-height:1.35;padding-top:5px}
        .feed .fs{display:flex;gap:7px;align-items:flex-start;font-size:12.5px;line-height:1.45;color:var(--smuted);margin-top:5px}
        .feed .fs .ic{width:13px;height:13px;margin-top:2px}
        .feed time{font-size:12px;color:var(--smuted);padding-top:6px}
        .feed .ok .fi{background:color-mix(in srgb,var(--ok) 16%,transparent);color:var(--ok)}.feed .fs.ok .ic{color:var(--ok)}
        .feed .warn .fi{background:color-mix(in srgb,var(--warnc) 18%,transparent);color:var(--warnc)}.feed .fs.warn .ic{color:var(--warnc)}
        .feed .err .fi{background:color-mix(in srgb,var(--err) 16%,transparent);color:var(--err)}.feed .fs.err .ic{color:var(--err)}
        .feed .tre .fi{background:color-mix(in srgb,var(--tre) 18%,transparent);color:var(--tre)}.feed .fs.tre .ic{color:var(--tre)}
        .feed .info .fi{background:color-mix(in srgb,var(--info) 16%,transparent);color:var(--info)}.feed .fs.info .ic{color:var(--info)}
        .feed .fs.ok,.feed .fs.tre{color:var(--sink)}
        .fempty{display:flex;align-items:center;gap:10px;padding:14px 0;color:var(--smuted);font-size:14px}.fempty .ic{width:18px;height:18px}
        /* ---- Notices, dialog, manual chests ---- */
        .notice{position:relative;display:flex;gap:12px;align-items:flex-start;border-left:5px solid var(--accent)}
        .notice.warning{border-left-color:var(--err)}
        .notice .ni{flex:none;width:26px;height:26px;border-radius:50%;display:grid;place-items:center;background:var(--accent);color:#fff;margin-top:1px}.notice .ni .ic{width:15px;height:15px}
        .notice.warning .ni{background:var(--err)}
        .notice .nb{flex:1;min-width:0}.notice .nt{font-weight:700;margin-bottom:2px}.notice .nx{white-space:pre-line}
        .notice .actions{margin-top:10px}
        .notice .nclose{flex:none;width:32px;height:32px;margin:-6px -8px 0 0;border:0;border-radius:8px;background:transparent;color:var(--smuted);font-size:20px;line-height:1;cursor:pointer}
        .card h2.in{margin:0 0 8px;font-size:var(--psize);color:var(--ptitle);line-height:1.2}
        .card ul{margin:6px 0 12px;padding-left:20px}
        dialog{width:min(560px,calc(100% - 32px));padding:20px 22px;border:1px solid var(--sline);border-radius:14px;background:var(--surface);color:var(--sink);backdrop-filter:var(--glass)}
        :root[data-accent="arena"] dialog{background:#1b1640}
        dialog::backdrop{background:rgba(5,10,14,.6)}
        .dhead{display:flex;align-items:center;justify-content:space-between;gap:12px;margin-bottom:6px}
        .dhead h2{margin:0;font-size:var(--psize);color:var(--ptitle)}
        .dclose{width:38px;height:38px;border-radius:9px;border:1px solid var(--sline);background:transparent;color:var(--sink);font-size:22px;line-height:1;cursor:pointer}
        .estimate{margin-top:8px;font-weight:600}
        .mtotal{font-weight:600;margin-bottom:6px}
        .mweek{display:flex;align-items:center;gap:8px;margin-top:8px;cursor:pointer}
        .mweek b{white-space:nowrap}.mweek span{color:var(--smuted);font-size:13px}
        .mhist{list-style:none;margin:10px 0 0;padding:0;max-height:190px;overflow:auto}
        .mhist li{display:flex;align-items:center;gap:12px;padding:5px 2px;border-top:1px solid var(--sline)}
        .mhist b{min-width:70px;text-align:right}.mhist span{flex:1;color:var(--smuted);font-size:13px}
        .mhist .mx{border:0;background:none;color:var(--smuted);font-size:18px;line-height:1;cursor:pointer;padding:2px 7px;border-radius:4px}
        .mhist .mx:hover{color:var(--err)}
        @media (max-width:640px){.row{flex-direction:column;align-items:flex-start}.hero{grid-template-columns:1fr}}
        /* ---- Grouped cards (settings, overlay, help) ---- */
        .cards{display:grid;grid-template-columns:repeat(auto-fit,minmax(440px,1fr));gap:16px;align-items:start}
        @media (max-width:980px){.cards{grid-template-columns:1fr}}
        .cards .wide{grid-column:1/-1}
        .scard{padding:18px 20px}
        .scard .ch{display:flex;gap:12px;align-items:flex-start;margin-bottom:6px}
        .scard .ch>.ic{width:38px;height:38px;padding:9px;border-radius:11px;background:color-mix(in srgb,var(--kicon) 16%,transparent);color:var(--kicon)}
        .scard h3{margin:0;font-size:16px;line-height:1.25;color:var(--sink)}
        .scard .ch p{margin:2px 0 0;font-size:13px;color:var(--smuted)}
        .scard .row:first-of-type{border-top:1px solid var(--sline)}
        .scard>p{font-size:14px;margin:10px 0 12px}
        /* Settings: two columns at most, the cards of a row as tall as each other. */
        .setgrid{grid-template-columns:repeat(auto-fit,minmax(min(100%,max(440px,calc((100% - 16px)/2))),1fr));align-items:stretch}
        .gcols,.gpair{display:grid;grid-template-columns:repeat(auto-fit,minmax(min(100%,max(300px,calc((100% - 32px)/2))),1fr));gap:0 32px}
        .gwide{grid-column:1/-1}
        .dcols{display:grid;grid-template-columns:repeat(auto-fit,minmax(min(100%,260px),1fr));gap:0 32px}
        .dcols .row>div:last-child{display:flex;align-items:center;gap:10px;flex:none}
        .gnum.dnum{width:72px}
        /* Chests and eliminations share their rows (title, automatic, per day, per week): they stay level side by side. */
        .gcols>.gcol:not(.gwide){display:grid;grid-template-rows:subgrid;grid-row:span 4}
        .gcol h4{display:flex;align-items:center;gap:8px;margin:14px 0 8px;font-size:12px;font-weight:700;letter-spacing:.12em;text-transform:uppercase;color:var(--smuted)}
        .gcol h4 .ic{width:16px;height:16px;color:var(--kicon)}
        .gpair .row{border-top:1px solid var(--sline);border-bottom:0}
        .gnum{width:100px;transition:border-color .2s,box-shadow .2s}
        .gnum.saved{border-color:#3fdc8a;box-shadow:0 0 0 3px rgba(63,220,138,.25)}
        .themes{display:grid;grid-template-columns:repeat(8,minmax(0,1fr));gap:10px;padding:12px 0 6px}
        .lookcard{container-type:inline-size}
        @container (max-width:1000px){.themes{grid-template-columns:repeat(4,minmax(0,1fr))}}
        @container (max-width:480px){.themes{grid-template-columns:repeat(2,minmax(0,1fr))}}
        .theme{display:flex;flex-direction:column;gap:8px;padding:8px;border-radius:12px;border:2px solid var(--sline);background:transparent;color:var(--sink);font:600 13px "Segoe UI",system-ui,sans-serif;cursor:pointer;text-align:left}
        .theme:hover{border-color:var(--kicon)}.theme.on{border-color:var(--kicon);box-shadow:0 0 0 3px color-mix(in srgb,var(--kicon) 25%,transparent)}
        .theme i{display:block;height:44px;border-radius:8px;position:relative;overflow:hidden}
        .theme i:after{content:"";position:absolute;right:8px;bottom:8px;width:34%;height:30%;border-radius:4px;background:var(--b)}
        .keys{display:flex;flex-direction:column;gap:10px;margin-top:10px}
        .key{display:grid;grid-template-columns:150px 1fr;align-items:center;gap:12px;font-size:14px}.key>span:first-child{white-space:nowrap}
        kbd{display:inline-block;min-width:26px;padding:3px 8px;border-radius:6px;border:1px solid var(--sline);border-bottom-width:3px;background:color-mix(in srgb,var(--sink) 5%,transparent);font:700 12px "Segoe UI",system-ui,sans-serif;text-align:center;white-space:nowrap}
        .stage{margin-top:12px;border-radius:12px;min-height:250px;display:grid;place-items:center;padding:16px;background:linear-gradient(160deg,#3b6fb6 0%,#6fa0d8 38%,#9cc26a 62%,#5d8a3c 100%);position:relative;overflow:hidden}
        .stage:before{content:"";position:absolute;inset:0;background:radial-gradient(60% 40% at 80% 10%,rgba(255,255,255,.35),transparent 70%)}
        .stage iframe{position:relative;border:0;width:460px;height:240px;max-width:100%;background:transparent}
        /* ---- Map tab ---- */
        #mapPane{grid-column:1/-1;display:grid;grid-template-columns:minmax(0,1fr) 300px;gap:18px;align-items:start}
        @media (max-width:1100px){#mapPane{grid-template-columns:1fr}}
        .mapbox{padding:12px;position:relative}
        .mapbar{display:flex;justify-content:space-between;gap:10px;flex-wrap:wrap;margin:0 2px 10px}
        .seg{display:inline-flex;padding:3px;border-radius:10px;background:color-mix(in srgb,var(--sink) 7%,transparent);gap:2px}
        .seg button{border:0;background:transparent;color:var(--smuted);font:600 13px "Segoe UI",system-ui,sans-serif;padding:6px 12px;border-radius:8px;cursor:pointer;display:inline-flex;gap:6px;align-items:center}
        .seg button .ic{width:15px;height:15px}
        .seg button.on{background:var(--surface);color:var(--sink);box-shadow:0 1px 3px rgba(0,0,0,.18)}
        :root[data-accent="arena"] .seg button.on{background:rgba(255,255,255,.14)}
        .mapcv{position:relative;border-radius:10px;overflow:hidden;background:#0d3a5c;aspect-ratio:1;max-height:calc(100vh - 190px);margin:0 auto;cursor:grab;touch-action:none}
        .mapcv.drag{cursor:grabbing}
        .mapcv canvas{display:block;width:100%;height:100%}
        .mapzoom{position:absolute;right:10px;top:10px;display:flex;flex-direction:column;gap:6px}
        .mapzoom button{width:34px;height:34px;border-radius:9px;border:0;background:rgba(10,15,24,.72);color:#fff;display:grid;place-items:center;cursor:pointer}
        .mapzoom button .ic{width:17px;height:17px}
        .maphint{font-size:12px;color:var(--smuted);margin:8px 4px 0;display:flex;justify-content:space-between;gap:10px;flex-wrap:wrap}
        .mapside{display:flex;flex-direction:column;gap:14px}
        .mapside .card h3{margin:0 0 8px;font-size:15px;color:var(--sink)}
        .mstats{display:grid;grid-template-columns:repeat(3,1fr);gap:8px}
        .mstats div{text-align:center}.mstats b{display:block;font-size:26px;line-height:1.1}.mstats span{font-size:12px;color:var(--smuted)}
        .mlist,.card .mlist{list-style:none;margin:0;padding:0}
        .mapsel{margin:0 2px 10px}.mapsel select{width:100%}
        .mmh{display:flex;justify-content:space-between;align-items:center}.mmh h3{margin:0}
        .card .mroute{list-style:none;margin:0;padding:0;max-height:340px;overflow:auto}
        .mroute li{display:grid;grid-template-columns:26px 1fr auto auto;gap:8px;align-items:center;padding:6px 0;border-top:1px solid var(--sline);font-size:13.5px}
        .mroute li:first-child{border-top:0}.mroute time{color:var(--smuted);font-size:12.5px}
        .mn{width:24px;height:24px;border-radius:50%;display:grid;place-items:center;font:700 11px Bahnschrift,"Segoe UI",sans-serif;color:#0b0f18;box-shadow:0 0 0 1.5px rgba(0,0,0,.35)}
        .mstorm{color:var(--tre)}.mstorm .ic{width:16px;height:16px}
        .sess .sh{display:flex;gap:12px;align-items:flex-start}
        .sess .si{flex:none;width:40px;height:40px;border-radius:12px;display:grid;place-items:center;background:color-mix(in srgb,var(--kicon) 16%,transparent);color:var(--kicon)}.sess .si .ic{width:20px;height:20px}
        .sgrid{display:grid;grid-template-columns:repeat(6,1fr);gap:8px;margin-top:12px}
        @media (max-width:900px){.sgrid{grid-template-columns:repeat(3,1fr)}}
        .sgrid div{text-align:center;padding:8px 4px;border-radius:10px;background:color-mix(in srgb,var(--sink) 5%,transparent)}
        .sgrid b{display:block;font-size:26px;line-height:1.1}.sgrid span{font-size:12px;color:var(--smuted)}
        .srec{display:flex;gap:8px;align-items:flex-start;margin-top:12px;font-size:13.5px}.srec .ic{width:18px;height:18px;color:var(--kicon)}
        .mlist li{display:grid;grid-template-columns:minmax(0,1fr) auto;gap:4px 10px;padding:8px 0;border-top:1px solid var(--sline);font-size:13.5px}
        .mlist li:first-child{border-top:0}
        .mlist .mb{grid-column:1/-1;height:5px;border-radius:3px;background:var(--strack);overflow:hidden}.mlist .mb i{display:block;height:100%;background:var(--accent)}
        .mlist small{color:var(--smuted)}
        .mleg{display:flex;flex-direction:column;gap:6px;font-size:13.5px}.mleg span{display:flex;align-items:center;gap:8px}.mleg i{width:11px;height:11px;border-radius:50%;box-shadow:0 0 0 1.5px rgba(0,0,0,.35)}
        body.perf *,body.perf *:before,body.perf *:after{transition:none!important;animation:none!important;backdrop-filter:none!important}
        /* ---- The counter's own window: its title bar is drawn here (drag to move, double click to maximize) ---- */
        .tbar{display:none}
        body.windowed{overflow:hidden}
        body.windowed .tbar{display:flex;justify-content:flex-end;position:fixed;top:0;left:0;right:0;height:34px;z-index:20;app-region:drag;user-select:none}
        body.windowed #shell{position:absolute;top:0;left:0;right:0;bottom:0;min-height:0}
        body.windowed #side{height:100vh;padding-top:44px}
        body.windowed #scroll{overflow:auto;height:100vh;padding-top:34px}
        body.windowed .brand,body.windowed .top{app-region:drag}
        body.windowed .top button,body.windowed .top select{app-region:no-drag}
        .wctl{display:flex;app-region:no-drag}
        .wctl button{width:46px;height:34px;padding:0;border:0;border-radius:0;background:transparent;color:var(--muted);display:grid;place-items:center;cursor:pointer;transition:background .12s,color .12s}
        .wctl button:hover{background:color-mix(in srgb,var(--ink) 12%,transparent);color:var(--ink)}
        .wctl button.x:hover{background:#b3261e;color:#fff}
        .wctl svg{display:block}
        /* Rarity gradients (locker tiles, rarity counters): from the rarity's color, or the theme's own pair. */
        [data-r]{--rf:color-mix(in srgb,var(--rc) 55%,#fff);--rt:color-mix(in srgb,var(--rc) 68%,#000)}
        :root[data-accent="infinito"] [data-r="rare"]{--rf:var(--r-rare-f);--rt:var(--r-rare-t)}:root[data-accent="infinito"] [data-r="epic"]{--rf:var(--r-epic-f);--rt:var(--r-epic-t)}
        :root[data-accent="infinito"] [data-r="legendary"]{--rf:var(--r-legendary-f);--rt:var(--r-legendary-t)}:root[data-accent="infinito"] [data-r="mythic"]{--rf:var(--r-mythic-f);--rt:var(--r-mythic-t)}
        /* The page's kicker (season above the title): Infinito only. */
        .top .kick{display:none}
        /* ---- Infinito: dark glass cards, Anton display type in capitals, pills, amber accent ---- */
        :root[data-accent="infinito"] .top .kick{display:block;font:800 11.5px "Segoe UI",system-ui,sans-serif;letter-spacing:.18em;text-transform:uppercase;color:var(--accent);margin-bottom:6px}
        :root[data-accent="infinito"] .top h1{letter-spacing:.01em;line-height:1.12}
        :root[data-accent="infinito"] .ttl{letter-spacing:.015em}
        :root[data-accent="infinito"] .card,:root[data-accent="infinito"] .panel,:root[data-accent="infinito"] .kpi,:root[data-accent="infinito"] .goal{border-radius:16px;box-shadow:inset 0 1px 0 rgba(255,255,255,.04);transition:border-color .15s,transform .15s,box-shadow .15s}
        :root[data-accent="infinito"] .kpi:hover,:root[data-accent="infinito"] .goal:hover,:root[data-accent="infinito"] .card.homeinf:hover{border-color:rgba(255,255,255,.16)}
        :root[data-accent="infinito"] .hero{border-width:1px;border-radius:18px}
        :root[data-accent="infinito"] :is(.hero .v,.kpi .v,.colpct b,.colnums b,.infbig,.infn b,.infw,.lvnums b,.mstats b,.sgrid b,.spn .v,.goal .v,.colcount b,.spf b){font-family:Anton,Impact,"Segoe UI",sans-serif;font-weight:400;font-stretch:normal;letter-spacing:.01em}
        :root[data-accent="infinito"] .hero .v{font-size:118px;line-height:.95;background:linear-gradient(180deg,#ffc2cd,#FF4D6D 72%);-webkit-background-clip:text;background-clip:text;color:transparent}:root[data-accent="infinito"] .kpi .v{font-size:38px}
        :root[data-accent="infinito"] .colgrp,:root[data-accent="infinito"] .colkick{letter-spacing:.1em}
        :root[data-accent="infinito"] .kpi .k{text-transform:uppercase;font-size:11.5px;letter-spacing:.05em}
        :root[data-accent="infinito"] .navi{border-radius:12px;position:relative}:root[data-accent="infinito"] .navi.on{background:color-mix(in srgb,var(--c) 14%,transparent)}:root[data-accent="infinito"] .navi.on .ic{color:var(--c)}
        :root[data-accent="infinito"] .navi.on::before{content:"";position:absolute;left:-16px;top:9px;bottom:9px;width:3px;border-radius:0 3px 3px 0;background:var(--c);box-shadow:0 0 14px var(--c)}
        :root[data-accent="infinito"] .brand .wm span{background:linear-gradient(90deg,#35D0FF,#8B5CFF);-webkit-background-clip:text;background-clip:text;color:transparent}
        :root[data-accent="infinito"] .brand .logo{box-shadow:0 6px 18px rgba(90,108,255,.35)}
        :root[data-accent="infinito"] .status,:root[data-accent="infinito"] .sbtn{border-radius:999px}
        :root[data-accent="infinito"] button.b{border-radius:999px;padding:8px 18px}
        :root[data-accent="infinito"] button.b.main{box-shadow:0 6px 20px color-mix(in srgb,var(--sec) 28%,transparent)}
        :root[data-accent="infinito"] .seg,:root[data-accent="infinito"] .ktabs{border-radius:999px;background:rgba(255,255,255,.04);border:1px solid var(--sline)}
        :root[data-accent="infinito"] .seg button{border-radius:999px}:root[data-accent="infinito"] .seg button.on{background:rgba(255,255,255,.1);color:#fff;box-shadow:inset 0 0 0 1px rgba(255,255,255,.12)}
        :root[data-accent="infinito"] select,:root[data-accent="infinito"] input[type=text],:root[data-accent="infinito"] input[type=number]{border-radius:10px}
        :root[data-accent="infinito"] .bar{border-radius:999px}:root[data-accent="infinito"] .bar i{border-radius:999px;background:linear-gradient(90deg,var(--sec),var(--sec2))}
        :root[data-accent="infinito"] dialog{border-radius:18px;background:#0f131b;box-shadow:0 30px 80px rgba(0,0,0,.6)}
        :root[data-accent="infinito"] :is(.colfil button.on,.colmk button.on,.infrun .infm span.w,.sncard .tag.snon){color:var(--secink)}
        :root[data-accent="infinito"] .notice .ni{color:var(--secink)}
        :root[data-accent="infinito"] .hlast .hlt .c{background:rgba(255,197,61,.14);color:#FFC53D}:root[data-accent="infinito"] .hlast .hlt .k2{background:rgba(255,77,109,.14);color:#ff8fa3}
        :root[data-accent="infinito"] .homeinf{background:radial-gradient(120% 120% at 100% 0,rgba(139,92,255,.32),transparent 60%),radial-gradient(90% 100% at 0 100%,rgba(53,208,255,.2),transparent 60%),linear-gradient(180deg,#121428,#0c0f1d);border-color:rgba(139,92,255,.35)}
        :root[data-accent="infinito"] .homeinf .k .ic{color:#35D0FF}
        :root[data-accent="infinito"] .jump button.on,:root[data-accent="infinito"] .jump button:hover{border-color:color-mix(in srgb,var(--sec) 50%,transparent);color:var(--sec)}
        :root[data-accent="infinito"] .colfil button,:root[data-accent="infinito"] .colmk button{border-radius:999px}
        /* The book's cards: a rarity bar on the left and a soft rarity glow instead of the top border; names in Anton. */
        :root[data-accent="infinito"] .colc{border-top-width:1px;border-top-color:var(--sline);box-shadow:inset 3px 0 0 var(--rc),inset 0 1px 0 rgba(255,255,255,.04);background:radial-gradient(110% 55% at 0 0,color-mix(in srgb,var(--rc) 13%,transparent),transparent 62%),var(--surface)}
        :root[data-accent="infinito"] .colc:not(.soon):hover{transform:translateY(-2px);border-color:color-mix(in srgb,var(--rc) 40%,transparent)}
        :root[data-accent="infinito"] .colname,:root[data-accent="infinito"] .spc .sph b{font-family:Anton,Impact,"Segoe UI",sans-serif;font-weight:400;font-size:19px;text-transform:uppercase;letter-spacing:.02em;line-height:1.15}
        :root[data-accent="infinito"] .colc .spi.pic{background:radial-gradient(circle at 50% 40%,color-mix(in srgb,var(--rc) 35%,transparent),color-mix(in srgb,var(--rc) 8%,transparent))}
        :root[data-accent="infinito"] .colrar button{background:linear-gradient(135deg,color-mix(in srgb,var(--rc) 24%,transparent),color-mix(in srgb,var(--rc) 6%,transparent))}
        :root[data-accent="infinito"] .colrar button.on{background:linear-gradient(135deg,var(--rf),var(--rt));border-color:transparent}
        :root[data-accent="infinito"] .coltags span{background:rgba(255,255,255,.07);color:rgba(255,255,255,.8)}:root[data-accent="infinito"] .coltags span.r{background:linear-gradient(135deg,var(--rf),var(--rt));color:#fff}
        /* Scrollbars in the colors of the theme. */
        #scroll::-webkit-scrollbar,html::-webkit-scrollbar{width:12px}
        #scroll::-webkit-scrollbar-track,html::-webkit-scrollbar-track{background:transparent}
        #scroll::-webkit-scrollbar-thumb,html::-webkit-scrollbar-thumb{background:color-mix(in srgb,var(--ink) 22%,transparent);border-radius:6px;border:3px solid transparent;background-clip:padding-box}
        .log::-webkit-scrollbar{width:8px}.log::-webkit-scrollbar-thumb{background:var(--sline);border-radius:4px}
        </style></head><body><div class="tbar"><div class="wctl">
          <button type="button" id="wmin"><svg width="10" height="10" viewBox="0 0 10 10" aria-hidden="true"><path d="M0 5.5h10" stroke="currentColor" stroke-width="1.1"/></svg></button>
          <button type="button" id="wmax"><svg width="10" height="10" viewBox="0 0 10 10" aria-hidden="true"><rect id="wmaxicon" x=".55" y=".55" width="8.9" height="8.9" fill="none" stroke="currentColor" stroke-width="1.1"/><path id="wresicon" d="M2.5 2.5V.55h6.95v6.95H7.5M.55 2.5h6.95v6.95H.55z" fill="none" stroke="currentColor" stroke-width="1.1" style="display:none"/></svg></button>
          <button type="button" id="wclose" class="x"><svg width="10" height="10" viewBox="0 0 10 10" aria-hidden="true"><path d="M.5.5l9 9M9.5.5l-9 9" stroke="currentColor" stroke-width="1.2"/></svg></button>
        </div></div>
        <div id="shell"><aside id="side"></aside><div id="scroll"><main id="main"><div id="app"><p class="note">…</p></div><aside id="activityPane" class="panel hidden"><h3 class="ttl"></h3><div class="log"></div></aside><section id="reportPane" class="hidden"><iframe id="rep" title="Report" scrolling="no"></iframe></section><section id="extraPane" class="hidden"></section><section id="mapPane" class="hidden"></section></main></div></div>
        <dialog id="dlg" aria-labelledby="dlgT"><div class="dhead"><h2 class="ttl" id="dlgT"></h2><button type="button" class="dclose" id="dlgX">×</button></div><div id="dlgB"></div></dialog>
        <script>
        const TOKEN='__TOKEN__',IC=__ICONS__,TABS=['home','report','kills','infinite','sprites','map','seasons','overlay','settings','help'],MAIN_TABS=['home','report','kills','infinite','sprites','map'];
        let S=null,tab=(()=>{const h=location.hash.slice(1);if(TABS.includes(h))return h;try{const t=localStorage.getItem('cc-gui-tab');return TABS.includes(t)?t:'home'}catch(e){return 'home'}})(),estimate=null,stopped=false,copied=false;
        const $=s=>document.querySelector(s);
        // In the counter's own window (?w=1): the title bar of the page, its buttons sent to the window.
        const host=window.chrome&&window.chrome.webview;let maximized=false;
        if(host&&new URLSearchParams(location.search).get('w')==='1')document.body.classList.add('windowed');
        const scroller=()=>document.body.classList.contains('windowed')?document.getElementById('scroll'):document.scrollingElement;
        function winBtn(a){if(host)host.postMessage({win:a})}
        function winTitles(){if(!S)return;const T=S.txt;$('#wmin').title=T.wMin;$('#wmin').setAttribute('aria-label',T.wMin);const m=maximized?T.wRestore:T.wMax;$('#wmax').title=m;$('#wmax').setAttribute('aria-label',m);$('#wclose').title=T.wClose;$('#wclose').setAttribute('aria-label',T.wClose)}
        if(host)host.addEventListener('message',e=>{const d=e.data;if(d&&typeof d.maximized==='boolean'){maximized=d.maximized;$('#wmaxicon').style.display=maximized?'none':'';$('#wresicon').style.display=maximized?'':'none';winTitles()}});
        const esc=s=>String(s??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
        const fmt=(s,...a)=>a.reduce((r,v,i)=>r.replace('{'+i+'}',v),s);
        async function api(action,value){const r=await fetch('/api/action',{method:'POST',headers:{'X-Token':TOKEN,'Content-Type':'application/json'},body:JSON.stringify({action,value})});const j=await r.json();await refresh(true);return j.result}
        async function refresh(force){if(stopped)return;try{const r=await fetch('/api/state',{headers:{'X-Token':TOKEN}});S=await r.json();render(force)}catch(e){if(S){$('#app').innerHTML='<div class="card">'+esc(S.txt.offline)+'</div>';appHtml=null;$('#activityPane').classList.add('hidden')}}}
        // A number saved as soon as it is typed (leaving the field or Enter), with a short green flash.
        async function saveNum(act,id,v){await api(act,v||'0');const e=document.getElementById(id);if(e){e.classList.add('saved');setTimeout(()=>e.classList.remove('saved'),1500)}}
        function busy(){const a=document.activeElement;return a&&a.closest&&a.closest('#app')&&/INPUT|SELECT|TEXTAREA/.test(a.tagName)}
        function busySide(){const a=document.activeElement;return a&&a.closest&&a.closest('#side')&&a.tagName==='SELECT'}
        function sw(id,on,act){return `<label class="switch"><input type="checkbox" id="${id}" ${on?'checked':''} onchange="api('${act}',this.checked)"><span></span></label>`}
        function row(title,help,control){return `<div class="row"><div><div class="t">${title}</div>${help?`<div class="h">${help}</div>`:''}</div><div>${control}</div></div>`}
        function sel(act,value,opts){return `<select onchange="api('${act}',this.value)">${opts.map(o=>`<option value="${esc(o[0])}" ${String(o[0])===String(value)?'selected':''}>${esc(o[1])}</option>`).join('')}</select>`}
        function setTab(t){const was=tab;tab=t;try{localStorage.setItem('cc-gui-tab',t)}catch(e){}render(true);if(t!==was)scroller().scrollTop=0}
        const NAV={home:'home',report:'chest',map:'map',kills:'crosshair',infinite:'infinity',sprites:'spirit',seasons:'calendar',overlay:'overlay',settings:'gear',help:'help'};
        // Each main tab's own color (the Infinito theme lights its menu item, its buttons and the glow at the top with it).
        const SEC={home:'#35D0FF',report:'#FFC53D',kills:'#FF4D6D',infinite:'#8B5CFF',sprites:'#D46BFF',map:'#2FD08A'};
        // The side bar: the app, its tabs, and what the counter is doing (with the account and, in a browser, quit).
        function side(T){
          const main=MAIN_TABS.filter(t=>t!=='map'||!S.perf),more=TABS.filter(t=>!MAIN_TABS.includes(t));
          const nb=t=>`<button class="navi ${t===tab?'on':''}" onclick="setTab('${t}')" title="${esc(T[t])}" style="--c:${SEC[t]||'var(--accent)'}">${IC[NAV[t]]}<span>${esc(T[t])}</span></button>`;
          const acct=S.profiles.length>1?`<div class="acct">${esc(T.profile)}<select aria-label="${esc(T.profile)}" onchange="api('profile',this.value)">${S.profiles.map(p=>`<option value="${esc(p.key)}" ${p.key===S.profileKey?'selected':''}>${esc(p.name)} (${esc(p.matches)})</option>`).join('')}</select></div>`:(S.player?`<div class="acct">${esc(T.account)}: ${esc(S.player)}</div>`:'');
          return `<div class="brand"><span class="logo">${IC.aftermatch}</span><div><b class="wm">AFTER<span>MATCH</span></b><small>Fortnite · v${esc(S.version)}</small></div></div>
            ${main.map(nb).join('')}<div class="navsep">${esc(T.navMore)}</div>${more.map(nb).join('')}
            <div class="sfoot"><div class="status ${S.status.kind}" title="${esc(S.status.text)}"><i></i><span>${esc(S.status.text)}</span></div>${seasonSel(T)}${acct}
            ${S.settings.windowed?'':`<button class="sbtn" onclick="quit()" title="${esc(T.quit)}">${IC.power}<span>${esc(T.quit)}</span></button>`}</div>`;
        }
        // The season shown everywhere (the current one by default, an older one, or all of them).
        function seasonSel(T){
          if(!S.seasons||S.seasons.length<2)return '';
          return `<div class="acct">${esc(T.season)}<select aria-label="${esc(T.season)}" onchange="api('seasonView',this.value)">${S.seasons.map(s=>`<option value="${esc(s.current?'current':s.id)}" ${s.id===S.seasonView?'selected':''}>${esc(s.name)}</option>`).join('')}</select></div>`;
        }
        // Above the tabs, while an older season (or all of them) is shown.
        function seasonBar(T){
          if(S.seasonCurrent)return '';
          return `<div class="card notice snbar" role="status"><span class="ni" aria-hidden="true">${IC.calendar}</span><div class="nb"><div class="nt">${esc(fmt(T.seasonViewing,S.seasonName||''))}</div><div class="nx">${esc(T.seasonViewingSub)}</div></div><button class="b main" onclick="api('seasonView','current')">${esc(T.seasonBack)}</button></div>`;
        }
        // ---- The Seasons tab: one card per season, asked for when the tab opens and again when the figures change.
        let SN=null,snKey=null,snLoading=false;
        async function loadSeasons(key){
          snLoading=true;
          try{const r=await fetch('/api/action',{method:'POST',headers:{'X-Token':TOKEN,'Content-Type':'application/json'},body:JSON.stringify({action:'seasonData'})});SN=(await r.json()).result;snKey=key}catch(e){}
          snLoading=false;if(tab==='seasons')render(true);
        }
        function seasons(T){
          const key=S.reportStamp+'|'+S.lang+'|'+S.seasonView;
          if(snKey!==key&&!snLoading)loadSeasons(key);
          let h=header(T,S.seasonView!=='all'?`<button class="b" onclick="api('seasonView','all')">${IC.layers}${esc(T.snSeeAll)}</button>`:'');
          if(!SN)return h+`<div class="card">${esc(T.spLoading)}</div>`;
          h+=`<p class="spintro">${esc(T.snIntro)}</p><div class="spgrid sngrid">`;
          h+=SN.map(s=>{
            const f=(v,l)=>`<div><b class="num">${esc(v)}</b><span>${esc(l)}</span></div>`;
            const go=s.current?'current':s.id;
            return `<div class="card kpi spc sncard${s.viewing?' on':''}" role="button" tabindex="0" title="${esc(T.snSee)}" onclick="api('seasonView','${esc(go)}')" onkeydown="if(event.key==='Enter')api('seasonView','${esc(go)}')">
              <div class="sph"><span class="spi">${IC.calendar}</span><div><b>${esc(s.name)}</b>${s.current?` <span class="tag">${esc(T.seasonNow)}</span>`:''}${s.viewing?` <span class="tag snon">${esc(T.snViewing)}</span>`:''}<div class="snp">${esc(s.period)}</div></div></div>
              ${s.n?`<div class="spn"><span class="v num">${esc(s.kills)}</span><span class="s">${esc(T.kiTotal).toLowerCase()}${s.game?' · '+esc(T.snGame):''} · ${esc(s.matches)} ${esc(T.matches)}</span></div>
              <div class="spf">${f(s.wins,T.snWins)}${f(s.kd,T.kiKd)}${f(s.killsPer,T.snKillsPer)}${f(s.bestKills,T.snBestKills)}</div>
              <div class="spf">${f(s.chests,T.chestsCap)}${f(s.chestsPer,T.snChestsPer)}${f(s.bestChests,T.snBestChests)}${s.treasures?f(s.treasures,T.treasures.toLowerCase()):''}</div>
              ${s.sprite?`<div class="spv snspr">${s.spriteImg?`<img src="${s.spriteImg}" alt="">`:IC.spirit}<span>${esc(T.snSprite)}: <b>${esc(s.sprite)}</b></span></div>`:''}`
              :`<p class="note">${esc(T.snEmpty)}</p>`}</div>`}).join('');
          return h+'</div>';
        }
        function header(T,buttons){
          const day=new Date().toLocaleDateString(S.locale,{weekday:'long',day:'numeric',month:'long'});
          return `<div class="top"><div>${S.seasonName?`<div class="kick">${esc(S.seasonName)}</div>`:''}<h1 class="ttl">${esc(T[tab])}</h1><div class="sub">${esc(day.charAt(0).toUpperCase()+day.slice(1))}</div></div>${buttons?`<div class="btnrow">${buttons}</div>`:''}</div>`;
        }
        function render(force){
          const T=S.txt;document.documentElement.lang=S.lang;if(document.title!==T.brand)document.title=T.brand;document.documentElement.dataset.accent=S.settings.theme||'infinito';document.documentElement.dataset.sec=tab;document.body.classList.toggle('perf',!!S.perf);
          if(tab==='map'&&S.perf)tab='report';
          if(!(busySide()&&!force)){const sd=side(T);if(force||sd!==sideHtml){$('#side').innerHTML=sd;sideHtml=sd}}
          if(!force&&busy())return;
          // A click in progress (button pressed, not released yet): rebuilding now would replace its button and the click
          // would be lost. The next refresh, 2 s later, catches up.
          if(!force&&pressedAt&&Date.now()-pressedAt<3000)return;
          $('#main').classList.toggle('home',tab==='home');
          let v='';
          if(tab==='home')v=home(T);else if(tab==='report')v=header(T,`<button class="b" onclick="openRecap()">${IC.sparkle}${esc(T.recap)}</button><button class="b main" onclick="api('openReportFile')">${IC.report}${esc(T.openInBrowser)}</button>`);else if(tab==='map')v=header(T,'');else if(tab==='sprites')v=sprites(T);else if(tab==='kills')v=kills(T);else if(tab==='infinite')v=infinite(T);else if(tab==='seasons')v=seasons(T);else if(tab==='overlay')v=overlay(T);else if(tab==='settings')v=settings(T);else if(tab==='help')v=help(T);
          // Rebuilt only when something changed: the buttons stay the same elements between two refreshes.
          const app=notices(T)+(['overlay','settings','help'].includes(tab)?'':seasonBar(T))+v;
          if(force||app!==appHtml){$('#app').innerHTML=app;appHtml=app}
          showActivity(T);showReport();showExtra(T);showMap(T);winTitles();
        }
        // pressedAt: when the mouse button went down (0 once released). Forgotten after 3 s in case the release was
        // missed (outside the window), so the page never stops refreshing.
        let appHtml=null,sideHtml=null,pressedAt=0;
        document.addEventListener('pointerdown',()=>{pressedAt=Date.now()},true);
        ['pointerup','pointercancel'].forEach(t=>document.addEventListener(t,()=>{pressedAt=0},true));
        let activityHtml=null;
        // The activity as a timeline, newest first: one entry per event (its time on the right, an icon for its kind),
        // the indented lines that follow it (match counted, treasure, warning...) as its details. The console's own
        // marks (✔ ⚠ ⚑ ★) give way to the icons.
        const FEED_ICON={ok:'check-circle',warn:'warning',err:'error',info:'info',tre:'star','':'clock'};
        function feed(T){
          if(!S.activity.length)return `<div class="fempty">${IC.clock}<span>${esc(T.noActivity)}</span></div>`;
          // A line with no time right after another one with no time is the rest of the same message.
          const items=[];let plain=false;
          for(const line of S.activity){
            let text=line.map(s=>s.t).join('');
            // Its kind: the color of the first colored part (the mark at its start), not of a figure inside it.
            const cls=(line.find(s=>s.t.trim()&&['err','warn','tre','ok','info'].includes(s.c))||{}).c||'';
            const indented=/^\s{2,}/.test(text);
            text=text.trim();
            let time='';const m=text.match(/^\[([^\]]+)\]\s*/);
            if(m){time=m[1].replace(/:\d\d(?=\s|$)/,'');text=text.slice(m[0].length)}
            text=text.replace(/^[✔↻⚠⚑★✓]+\s*/,'');
            if(!text){plain=false;continue}
            if(items.length&&(indented||(plain&&!m)))items[items.length-1].sub.push({text,cls});
            else items.push({text,cls,time,sub:[]});
            if(!indented)plain=!m;
          }
          // A plain event ("Match over: analyzing…") takes the kind of what came of it (match counted, treasure).
          for(const it of items)if(!it.cls)it.cls=(it.sub.find(s=>s.cls==='ok'||s.cls==='tre')||{}).cls||'';
          return '<ul class="feed">'+items.reverse().map(it=>`<li class="${it.cls}"><span class="fi">${IC[FEED_ICON[it.cls]]}</span><div class="fb"><div class="ft">${esc(it.text)}</div>${it.sub.map(s=>`<div class="fs ${s.cls}">${IC[s.cls?FEED_ICON[s.cls]:'arrow']}<span>${esc(s.text)}</span></div>`).join('')}</div>${it.time?`<time class="num">${esc(it.time)}</time>`:'<span></span>'}</li>`).join('')+'</ul>';
        }
        function showActivity(T){
          const pane=$('#activityPane');
          pane.classList.toggle('hidden',tab!=='home');
          if(tab!=='home')return;
          pane.querySelector('h3').innerHTML=`${esc(T.activity)}<small>${esc(T.recent)}</small>`;
          // Keep the scrolling element mounted while new log entries arrive.
          const log=pane.querySelector('.log');
          const html=feed(T);
          if(activityHtml===html)return;
          const top=log.scrollTop;
          log.innerHTML=html;
          log.scrollTop=top;
          activityHtml=html;
        }
        // The report, in the window: loaded once, then again only when the counter rewrote it (new match, setting...).
        // The "Map" tab is the same page, scrolled to its map.
        let repStamp=null,repObs=null;
        function fitReport(){const f=$('#rep');try{const m=f.contentDocument.querySelector('main');f.style.height=Math.ceil(m.getBoundingClientRect().height)+'px'}catch(e){}}
        function showReport(){
          const pane=$('#reportPane'),f=$('#rep'),on=tab==='report';pane.classList.toggle('hidden',!on);
          if(!on||S.reportStamp===repStamp)return;
          const y=scroller().scrollTop;repStamp=S.reportStamp;
          f.onload=()=>{fitReport();scroller().scrollTop=y;try{if(repObs)repObs.disconnect();repObs=new ResizeObserver(fitReport);repObs.observe(f.contentDocument.querySelector('main'))}catch(e){}};
          f.src='/report?t='+TOKEN+'&v='+encodeURIComponent(repStamp);
        }
        // ---- The Elementals tab: chests per sprite carried, asked for when the tab opens and again when the figures change.
        let SD=null,sdKey=null,sdLoading=false;
        async function loadSprites(key){
          sdLoading=true;
          try{const r=await fetch('/api/action',{method:'POST',headers:{'X-Token':TOKEN,'Content-Type':'application/json'},body:JSON.stringify({action:'spriteData'})});SD=(await r.json()).result;sdKey=key}catch(e){}
          sdLoading=false;if(tab==='sprites'||tab==='report')render(true);
        }
        // Its own tabs (kept in this browser): the season's collection, and the chests per sprite. An earlier season has
        // no collection: the chests only.
        let spTab=(()=>{try{return localStorage.getItem('cc-sptab')||'collection'}catch(e){return 'collection'}})();
        function setSpTab(t){spTab=t;try{localStorage.setItem('cc-sptab',t)}catch(e){}render(true);scroller().scrollTop=0}
        // The collection book: its filters (kept in this browser), the marks (a look, "*" = the sprite's every look, kind
        // "*" = every sprite, confirmed first).
        let colF=(()=>{try{return JSON.parse(localStorage.getItem('cc-colf')||'{}')||{}}catch(e){return {}}})();
        function setColF(k,v){colF[k]=k==='rar'&&colF[k]===v?'':v;try{localStorage.setItem('cc-colf',JSON.stringify(colF))}catch(e){}render(true)}
        async function spriteMark(kind,mark,on,look){sdKey=null;await api('spriteMark',{kind,mark,on,look:look||null});render(true)}
        function colAsk(mark,on){
          const T=S.txt,C=SD&&SD.collection,d=$('#dlg');if(!C)return;
          const q=mark==='collected'?(on?fmt(T.colAskMark,Number(C.forms).toLocaleString(S.locale)):T.colAskUnmark):(on?fmt(T.colAskMaster,Number(C.forms).toLocaleString(S.locale)):T.colAskUnmaster);
          $('#dlgT').textContent=T.colBook;$('#dlgX').setAttribute('aria-label',T.close);
          $('#dlgB').innerHTML=`<p style="margin-top:0">${esc(q)}</p><div class="actions"><button class="b main" onclick="$('#dlg').close();spriteMark('*','${mark}',${on})">${esc(T.colConfirm)}</button><button class="b" onclick="$('#dlg').close()">${esc(T.colCancel)}</button></div>`;
          if(!d.open)d.showModal();
        }
        // A rarity's color: the theme's own (--r-rare...) when it has one, else the catalog's.
        const rcol=(id,c)=>`var(--r-${id},${c})`;
        function colCard(T,c,color){
          const n=v=>Number(v).toLocaleString(S.locale),k=esc(c.kind),L=c.outLooks,allGot=c.collected>=L,allMst=c.mastered>=L;
          const tags=`<span class="r">${esc(c.rarityName)}</span><span>${esc(c.available?c.originName:T.colSoonTag)}</span>${c.originSeason?`<span>${esc(c.originSeason)}</span>`:''}${c.until?`<span class="lv">${esc(fmt(c.gone?T.colLeft:T.colLeaves,c.until))}</span>`:''}`;
          // A look, as a locker tile: click it to tick it collected or untick it (also one a Victory Royale ticked), the
          // crown masters it, the small number is how many matches it was carried in.
          const tiles=c.looks.map(l=>{
            const img=l.img?`<img src="${l.img}" alt="">`:'';
            // Locked: the sprite not back yet, or a look out later (Frozen on December 24).
            if(!c.available||l.soon)return `<div class="colvt soon"><div class="colvb" title="${esc(l.name+' · '+(l.soon?fmt(T.colAvailableOn,l.from):c.fromLong?fmt(T.colAvailableOn,c.fromLong):T.colSoonTag))}">${img}<span class="lk">${IC.lock}</span><span class="n"><span>${esc(l.name)}</span></span></div></div>`;
            const state=l.mastered?T.colMasteredLook:l.collected?T.colGot:T.colMissingLook,crown=l.mastered?T.colCrownOff:T.colCrownOn;
            const tip=`${l.name} · ${state}\n${l.auto?fmt(T.colAuto,l.autoDate):l.collected?T.colTapUnmark:T.colTapMark}`;
            return `<div class="colvt${l.collected?' got':''}${l.mastered?' mst':''}"><button type="button" class="colvb" aria-pressed="${l.collected}" aria-label="${esc(l.name+' · '+state)}" title="${esc(tip)}" onclick="spriteMark('${k}','collected',${!l.collected},'${esc(l.key)}')">${img}<span class="n">${l.collected?IC.check:''}<span>${esc(l.name)}</span></span></button>`
              +`<button type="button" class="colcr" aria-pressed="${l.mastered}" title="${esc(crown)}" aria-label="${esc(crown)}" onclick="spriteMark('${k}','mastered',${!l.mastered},'${esc(l.key)}')">${IC.crown}</button>`
              +`${l.carried?`<span class="colcar" title="${esc(l.carried===1?T.colCarriedLook1:fmt(T.colCarriedLook,n(l.carried)))}">${n(l.carried)}</span>`:''}</div>`}).join('');
          const seg=c.looks.filter(l=>!l.soon).map(l=>`<i class="${l.mastered?'mst':l.collected?'got':''}"></i>`).join('');
          const stat=c.matches?fmt(c.matches===1?T.colCarried1:T.colCarried,n(c.matches),c.minutes.toLocaleString(S.locale,{maximumFractionDigits:1})):'';
          const info=`<button type="button" class="colinfo" title="${esc(T.colInfo)}" aria-label="${esc(T.colInfo)}">${IC.info}</button><div class="colpop" role="tooltip"><b>${esc(T.colAbility)}</b><p>${esc(c.ability)}</p>${stat?`<b>${esc(T.colInReplays)}</b><p>${esc(stat)}</p>`:''}</div>`;
          return `<div class="kpi spc colc${c.available?'':' soon'}" data-r="${esc(c.rarity)}" style="--rc:${rcol(c.rarity,color)}"><div class="colct"><span class="spi pic">${c.img?`<img src="${c.img}" alt="">`:IC.spirit}</span><div class="colcn"><b class="colname" title="${esc(c.name)}">${esc(c.name)}</b><div class="coltags">${tags}</div></div>`
            +`<div class="colside">${c.available?`<div class="colcount"><b class="num">${n(c.collected)}</b>/${n(L)}</div>`:''}<div class="colbtns"><button type="button" class="colwish${c.wish?' on':''}" aria-pressed="${c.wish}" title="${esc(T.colWishTip)}" aria-label="${esc(T.colWishTip)}" onclick="spriteMark('${k}','wish',${!c.wish})">${IC.star}</button>${info}</div></div></div>`
            +`<div class="colvs ${c.looks.length<=2?'n2':c.looks.length<=4?'n4':'n8'}">${tiles}</div><div class="colseg">${seg}</div>`
            +`${c.available?`<div class="colmk"><button type="button" class="${allGot?'on':''}" onclick="spriteMark('${k}','collected',${!allGot},'*')">${allGot?IC.check:''}${esc(allGot?T.colUnmarkSprite:T.colMarkSprite)}</button><button type="button" class="${allMst?'on':''}" onclick="spriteMark('${k}','mastered',${!allMst},'*')">${IC.crown}${esc(allMst?T.colUnmasterSprite:T.colMasterSprite)}</button></div>`:''}</div>`;
        }
        // A card of the calendar's: a secret sprite ("?" and its looks, like the game's), a look out later for several
        // sprites (one card with them all) or a secret look for every sprite.
        function upCard(T,u,color){
          const n=v=>Number(v).toLocaleString(S.locale),lock=`<span class="lk">${IC.lock}</span>`;
          const head=(mark,title,tags)=>`<div class="colct"><span class="spi pic colq">${mark}</span><div class="colcn"><b class="colname">${esc(title)}</b><div class="coltags">${tags}</div></div></div>`;
          if(u.type==='sprite'){
            const tiles=Array.from({length:u.forms},()=>`<div class="colvt soon"><div class="colvb" title="${esc(T.colSecretSprite)}"><span class="q">?</span>${lock}</div></div>`).join('');
            return `<div class="kpi spc colc soon colsec" style="--rc:var(--smuted)">${head('?',T.colSecretSprite,`<span class="nw">${esc(T.colNew)}</span><span>${esc(fmt(T.colFormsN,n(u.forms)))}</span>`)}<div class="colvs ${u.forms<=2?'n2':u.forms<=4?'n4':'n8'}">${tiles}</div>${u.out?`<p class="colsn">${esc(T.colOutSprite)}</p>`:''}</div>`;
          }
          if(u.type==='look')return `<div class="kpi spc colc soon colvar">${head('+',T.colPlusLook+' · '+u.name,`<span>${esc(fmt(T.colSpritesN,n(u.tiles.length)))}</span>`)}<div class="colvw">${u.tiles.map(t=>`<div class="colvt soon" data-r="${esc(t.rarity)}" style="--rc:${rcol(t.rarity,color(t.rarity))}"><div class="colvb" title="${esc(t.name+' · '+u.name+' · '+fmt(T.colAvailableOn,u.fromLong))}">${t.img?`<img src="${t.img}" alt="">`:''}${lock}<span class="n"><span>${esc(t.name)}</span></span></div></div>`).join('')}</div></div>`;
          return `<div class="kpi spc colc soon colvar">${head('?',T.colPlusLook+' · '+T.colSecretLook,`<span class="nw">${esc(T.colNew)}</span><span>${esc(T.colAllSprites)}</span>`)}<p class="colsn">${esc(u.out?T.colOutLook:T.colSecretLookNote)}</p></div>`;
        }
        function collection(T,C){
          const n=v=>Number(v).toLocaleString(S.locale),st=colF.st||'all',rar=colF.rar||'',org=colF.org||'';
          const allGot=C.forms>0&&C.collected>=C.forms,allMst=C.forms>0&&C.mastered>=C.forms,color=id=>(C.rarities.find(r=>r.id===id)||{}).color||'var(--accent)';
          // The header: progress, collected and mastered forms out now, per rarity (a rarity filters the cards), all at once.
          let h=`<div class="card colhead"><div class="colh1"><div><div class="colkick">${esc(T.colBook)}${S.seasonName?' · '+esc(S.seasonName):''}</div><p>${esc(T.colIntro)}</p></div><div class="colpct"><b class="num">${n(C.percent)}%</b><span>${esc(T.colProgress)}</span></div></div>`
            +`<div class="colseg colhseg" title="${esc(n(C.collected)+" / "+n(C.forms))}">${C.cards.filter(c=>c.available).map(c=>c.looks.filter(l=>!l.soon).map(l=>`<i data-r="${esc(c.rarity)}" style="--rc:${rcol(c.rarity,color(c.rarity))}" class="${l.mastered?"mst":l.collected?"got":""}"></i>`).join("")).join("")}</div>`
            +`<div class="colnums"><div><b class="num">${n(C.collected)}</b><span>/ ${n(C.forms)} · ${esc(T.colCollected)}</span></div><div><b class="num">${n(C.mastered)}</b><span>${esc(T.colMastered)}</span></div>${C.wishes?`<div><b class="num">${n(C.wishes)}</b><span>${esc(T.colWishes)}</span></div>`:''}</div>`
            +`<div class="colrar">${C.rarities.map(r=>`<button type="button" data-r="${r.id}" style="--rc:${rcol(r.id,r.color)}" class="${rar===r.id?'on':''}" aria-pressed="${rar===r.id}" onclick="setColF('rar','${r.id}')">${esc(r.name)} <b class="num">${n(r.collected)}/${n(r.forms)}</b></button>`).join('')}</div>`
            +`<div class="colact"><button type="button" class="b main" onclick="openColShare()">${IC.sparkle}${esc(T.colShare)}</button><button type="button" class="b" onclick="colAsk('collected',${!allGot})">${IC.check}${esc(allGot?T.colUnmarkAll:T.colMarkAll)}</button><button type="button" class="b" onclick="colAsk('mastered',${!allMst})">${IC.crown}${esc(allMst?T.colUnmasterAll:T.colMasterAll)}</button></div></div>`;
          // A look out later than its sprite (Frozen on December 24) leaves the card: one card in "Coming soon" shows it
          // for every sprite, as the game does.
          const cards=C.cards.map(c=>c.available&&c.looks.some(l=>l.soon)?{...c,looks:c.looks.filter(l=>!l.soon)}:c);
          const oname=o=>(cards.find(c=>(c.origin==='infinite')===(o==='infinite'))||{}).originName||'';
          const chip=(key,v,label,cur)=>`<button type="button" class="${cur===v?'on':''}" aria-pressed="${cur===v}" onclick="setColF('${key}','${v}')">${esc(label)}</button>`;
          h+=`<div class="colfil">${[['all',T.colFAll],['missing',T.colFMissing],['collected',T.colCollected],['mastered',T.colMastered],['wish',T.colFWish]].map(([v,l])=>chip('st',v,l,st)).join('')}<span class="sep"></span>`
            +`${[['',T.colFAllOrigins],['infinite',oname('infinite')],['vault',oname('vault')],['soon',T.colSoonTag]].map(([v,l])=>chip('org',v,l,org)).join('')}</div>`;
          const show=cards.filter(c=>(!rar||c.rarity===rar)
            &&(org===''||(org==='soon'?!c.available:c.available&&(org==='infinite'?c.origin==='infinite':c.origin!=='infinite'&&c.origin!=='secret')))
            &&(st==='all'||(st==='missing'?c.available&&c.collected<c.outLooks:st==='collected'?c.collected>0:st==='mastered'?c.mastered>0:c.wish)));
          if(!show.length)h+=`<div class="card" style="margin-top:12px"><p class="note" style="margin:0">${esc(T.colEmpty)}</p></div>`;
          // The cards out now by rarity, then the ones coming back later.
          for(const r of C.rarities){
            const cs=show.filter(c=>c.available&&c.rarity===r.id);
            if(cs.length)h+=`<div class="colgrp" style="--rc:${rcol(r.id,r.color)}">${esc(r.name)} <span>${n(r.collected)}/${n(r.forms)}</span></div><div class="spgrid colgrid">${cs.map(c=>colCard(T,c,r.color)).join('')}</div>`;
          }
          // The calendar's secret sprites seen in the replays, by their codename until the next version names them.
          const rev=show.filter(c=>c.available&&c.rarity==='secret');
          if(rev.length)h+=`<div class="colgrp" style="--rc:var(--accent)">${esc(T.colRevealed)} <span>${n(rev.reduce((a,c)=>a+c.collected,0))}/${n(rev.reduce((a,c)=>a+c.outLooks,0))}</span></div><div class="spgrid colgrid">${rev.map(c=>colCard(T,c,'var(--accent)')).join('')}</div>`;
          // What the calendar holds besides the sprites (a look for all of them, the secrets): with no filter but "Coming soon".
          const ups=!rar&&st==='all'&&(org===''||org==='soon')?(C.upcoming||[]):[];
          const block=items=>{const wide=items.filter(i=>i.wide),grid=items.filter(i=>!i.wide);return (wide.length?`<div class="colwides">${wide.map(i=>i.html).join('')}</div>`:'')+(grid.length?`<div class="spgrid colgrid">${grid.map(i=>i.html).join('')}</div>`:'')};
          const outUps=ups.filter(u=>u.out);
          if(outUps.length)h+=`<div class="colgrp" style="--rc:var(--accent)">${esc(T.colOutGroup)}</div>`+block(outUps.map(u=>({wide:u.type!=='sprite',html:upCard(T,u,color)})));
          const soon=show.filter(c=>!c.available).map(c=>({key:c.fromKey,long:c.fromLong,wide:false,html:colCard(T,c,color(c.rarity))}))
            .concat(ups.filter(u=>!u.out).map(u=>({key:u.fromKey,long:u.fromLong,wide:u.type!=='sprite',html:upCard(T,u,color)})));
          // By date, the ones without a date announced last.
          soon.sort((a,b)=>(a.key==null)-(b.key==null)||String(a.key).localeCompare(String(b.key)));
          for(const d of [...new Set(soon.map(i=>i.long))])h+=`<div class="colgrp" style="--rc:var(--smuted)">${esc(T.colSoonTag)}${d?` <span>${esc(d)}</span>`:''}</div>`+block(soon.filter(i=>i.long===d));
          if(C.calendar&&C.calendar.length)h+=`<div class="card colcal"><div class="colkick">${esc(T.colCalendar)}</div><div class="colcalr">${C.calendar.map(g=>`<div class="${g.soon?'soon':''}"><b>${esc(g.date)}${g.launch?' · '+esc(T.colLaunch):g.soon?' · '+esc(T.colSoonTag):''}</b>${g.parts.map(p=>`<span><i>${esc(p.label)}</i> ${esc(p.text)}</span>`).join('')}</div>`).join('')}</div><p class="note" style="margin:10px 0 0">${esc(T.colCalNote)}</p></div>`;
          return h;
        }
        function sprites(T){
          const key=S.reportStamp+'|'+S.lang+'|'+S.seasonView;
          if(sdKey!==key&&!sdLoading)loadSprites(key);
          let h=header(T,'');
          if(!SD)return h+`<div class="card">${esc(T.spLoading)}</div>`;
          // The season's collection book. An earlier season has none: its chests per sprite (also in Chests > Statistics).
          if(SD.collection)return h+collection(T,SD.collection);
          return h+spriteChests(T);
        }
        // The chests per sprite carried (Chests > Statistics, and the Sprites tab of an earlier season).
        function spriteChests(T){
          let h='';
          if(!SD.rows.length)return `<div class="card spempty">${IC.spirit}<div><b>${esc(T.spEmptyT)}</b><p>${esc(SD.skipped?T.spOld:T.spEmpty)}</p></div></div>`;
          const max=Math.max(1,...SD.rows.map(r=>r.chests)),n=v=>Number(v).toLocaleString(S.locale);
          h+=`<p class="spintro">${esc(fmt(T.spIntro,n(SD.total),n(SD.matches)))}${SD.skipped?' '+esc(fmt(T.spSkipped,n(SD.skipped))):''}</p><div class="spgrid">`;
          for(const r of SD.rows){
            const kinds=r.kinds.map(k=>`<li${k.n?'':' class="z"'}><span>${esc(k.name)}</span><span class="spk"><i style="width:${r.chests?Math.round(100*k.n/r.chests):0}%"></i></span><b class="num">${n(k.n)}</b></li>`).join('');
            const vars=r.variants.length?`<div class="spv">${r.variants.map(v=>`<span>${v.img?`<img src="${v.img}" alt="">`:''}${esc(v.name)} <b>${n(v.n)}</b></span>`).join('')}</div>`:'';
            const pm=r.perMin==null?'—':r.perMin.toLocaleString(S.locale,{maximumFractionDigits:2});
            h+=`<div class="kpi spc${r.none?' none':''}"><div class="sph"><span class="spi${r.img?' pic':''}">${r.img?`<img src="${r.img}" alt="">`:IC.spirit}</span><div><b>${esc(r.name)}</b>${vars}</div></div>
              <div class="spn"><span class="v num">${n(r.chests)}</span><span class="s">${esc(T.spChests)} · ${r.share}%</span></div><div class="bar"><i style="width:${Math.round(100*r.chests/max)}%"></i></div>
              <div class="spf"><div><b class="num">${n(r.opened)}</b><span>${esc(T.spOpened)}</span></div><div><b class="num">${n(r.destroyed)}</b><span>${esc(T.spDestroyed)}</span></div><div><b class="num">${n(r.treasures)}</b><span>${esc(T.spTreasures)}</span></div>${r.none?'':`<div><b class="num">${pm}</b><span>${esc(T.spPerMin)}</span></div>`}</div>
              ${r.none?'':`<div class="s spm">${esc(fmt(r.matches===1?T.spCarried1:T.spCarried,n(r.matches),r.minutes.toLocaleString(S.locale,{maximumFractionDigits:1})))}</div>`}
              ${kinds?`<ul class="spkl">${kinds}</ul>`:''}</div>`;
          }
          return h+'</div>';
        }
        // ---- Chests > Statistics, under the report's own statistics: the chests per sprite and per vehicle (were tabs of
        // their own). The report tells which of its tabs is open (message "rtab"); the last one is remembered by the page.
        // ?rtab=stats (address of the page): opens the report on that tab (tests, shortcuts).
        let rtab=(()=>{const q=new URLSearchParams(location.search).get('rtab');try{if(q)localStorage.setItem('chestcounter-rtab',q);return localStorage.getItem('chestcounter-rtab')||'summary'}catch(e){return q||'summary'}})(),extraHtml=null;
        window.addEventListener('message',e=>{if(e.origin===location.origin&&e.data&&e.data.cc==='rtab'){rtab=e.data.id;if(S)showExtra(S.txt)}});
        function showExtra(T){
          const pane=$('#extraPane'),on=tab==='report'&&rtab==='stats';pane.classList.toggle('hidden',!on);
          if(!on)return;
          const key=S.reportStamp+'|'+S.lang+'|'+S.seasonView;
          if(sdKey!==key&&!sdLoading)loadSprites(key);
          if(vdKey!==key&&!vdLoading)loadVehicles(key);
          const wait=`<div class="card">${esc(T.spLoading)}</div>`;
          const html=`<h2 class="kisec ttl" id="x-spr">${IC.spirit}<span>${esc(T.bySprite)}</span><small>${esc(T.bySpriteSub)}</small></h2>${SD?spriteChests(T):wait}`
            +`<h2 class="kisec ttl" id="x-veh">${IC.car}<span>${esc(T.byVehicle)}</span><small>${esc(T.byVehicleSub)}</small></h2>${VD?vehiclesBody(T):wait}`;
          if(html!==extraHtml){pane.innerHTML=html;extraHtml=html}
        }
        // The chests counted from each vehicle (destroyed by driving into them, mostly), with the chests destroyed on foot
        // as the last card to compare.
        let VD=null,vdKey=null,vdLoading=false;
        async function loadVehicles(key){
          vdLoading=true;
          try{const r=await fetch('/api/action',{method:'POST',headers:{'X-Token':TOKEN,'Content-Type':'application/json'},body:JSON.stringify({action:'vehicleData'})});VD=(await r.json()).result;vdKey=key}catch(e){}
          vdLoading=false;if(tab==='report')render(true);
        }
        function vehiclesBody(T){
          let h='';
          if(!VD.rows.length)return `<div class="card spempty">${IC.car}<div><b>${esc(T.veEmptyT)}</b><p>${esc(VD.skipped&&!VD.matches?T.veOld:T.veEmpty)}</p></div></div>`;
          const max=Math.max(1,...VD.rows.map(r=>r.chests)),n=v=>Number(v).toLocaleString(S.locale),d=v=>v==null?'—':v.toLocaleString(S.locale,{maximumFractionDigits:2}),one=v=>v.toLocaleString(S.locale,{maximumFractionDigits:1});
          h+=`<p class="spintro">${esc(fmt(T.veIntro,n(VD.total),n(VD.matches),one(VD.minutes),one(VD.km)))}${VD.skipped?' '+esc(fmt(T.spSkipped,n(VD.skipped))):''}`;
          if(VD.destroyedAll)h+=`<br>${esc(fmt(T.veShare,n(VD.destroyedInVehicles),n(VD.destroyedAll),Math.round(100*VD.destroyedInVehicles/VD.destroyedAll)))}`;
          h+=`</p><div class="spgrid">`;
          const kl=r=>r.kinds.length?`<ul class="spkl">${r.kinds.map(k=>`<li><span>${esc(k.name)}</span><span class="spk"><i style="width:${r.chests?Math.round(100*k.n/r.chests):0}%"></i></span><b class="num">${n(k.n)}</b></li>`).join('')}</ul>`:'';
          for(const r of VD.rows){
            h+=`<div class="kpi spc"><div class="sph"><span class="spi">${IC[r.icon]||IC.car}</span><div><b>${esc(r.name)}</b></div></div>
              <div class="spn"><span class="v num">${n(r.chests)}</span><span class="s">${esc(T.spChests)} · ${r.share}%</span></div><div class="bar"><i style="width:${Math.round(100*r.chests/max)}%"></i></div>
              <div class="spf"><div><b class="num">${n(r.destroyed)}</b><span>${esc(T.spDestroyed)}</span></div><div><b class="num">${n(r.treasures)}</b><span>${esc(T.spTreasures)}</span></div><div><b class="num">${d(r.perMin)}</b><span>${esc(T.spPerMin)}</span></div><div><b class="num">${d(r.perKm)}</b><span>${esc(T.vePerKm)}</span></div></div>
              <div class="s spm">${esc(fmt(r.matches===1?T.veUsed1:T.veUsed,n(r.matches),n(r.rides),one(r.minutes),one(r.km)))}</div>${kl(r)}</div>`;
          }
          const f=VD.foot;
          if(f.chests)h+=`<div class="kpi spc none"><div class="sph"><span class="spi">${IC.route}</span><div><b>${esc(T.veFoot)}</b><div class="spv">${esc(T.veFootSub)}</div></div></div>
            <div class="spn"><span class="v num">${n(f.chests)}</span><span class="s">${esc(T.spChests)}</span></div>
            <div class="spf"><div><b class="num">${n(f.opened)}</b><span>${esc(T.spOpened)}</span></div><div><b class="num">${n(f.destroyed)}</b><span>${esc(T.spDestroyed)}</span></div><div><b class="num">${n(f.treasures)}</b><span>${esc(T.spTreasures)}</span></div></div></div>`;
          h+='</div>';
          if(VD.unrecorded)h+=`<p class="spintro" style="margin-top:14px">${IC.warning} ${esc(fmt(T.veUnrec,n(VD.unrecorded),n(VD.unrecordedMatches)))}</p>`;
          return h+`<p class="spintro" style="margin-top:6px">${esc(T.veSkin)}</p>`;
        }
        // ---- The Kills tab: the player's eliminations, and how they go with the rest (sprites, vehicles, chests).
        let KD=null,kdKey=null,kdLoading=false;
        async function loadKills(key){
          kdLoading=true;
          try{const r=await fetch('/api/action',{method:'POST',headers:{'X-Token':TOKEN,'Content-Type':'application/json'},body:JSON.stringify({action:'killData'})});KD=(await r.json()).result;kdKey=key}catch(e){}
          kdLoading=false;if(tab==='kills')render(true);
        }
        // The tab's own tabs (kept in this browser): Summary, Live, Sprites, Squad, Details, Matches.
        // ?ktab=matches (address of the page): opens on that sub-tab (tests, shortcuts).
        let kTab=(()=>{const q=new URLSearchParams(location.search).get('ktab');if(q)return q;try{return localStorage.getItem('cc-ktab')||'summary'}catch(e){return 'summary'}})();
        function setKTab(t){kTab=t;try{localStorage.setItem('cc-ktab',t)}catch(e){}render(true);scroller().scrollTop=0}
        function kills(T){
          const key=S.reportStamp+'|'+S.lang+'|'+S.seasonView;
          if(kdKey!==key&&!kdLoading)loadKills(key);
          let h=header(T,'');
          // Three tabs: Summary (with the live mode), Analysis (sprites, squad, details), Matches. The old ones lead to theirs.
          const tabs=[['summary',T.ktSummary],['analysis',T.ktAnalysis],['matches',T.ktMatches]];
          kTab=({live:'summary',sprites:'analysis',squad:'analysis',details:'analysis'})[kTab]||kTab;
          if(!tabs.some(t=>t[0]===kTab))kTab='summary';
          h+=`<div class="seg ktabs">${tabs.map(([k,t])=>`<button type="button" class="${k===kTab?'on':''}" onclick="setKTab('${k}')">${k==='summary'&&S.streamLive?'<span class="ktdot"></span>':''}${esc(t)}</button>`).join('')}</div>`;
          if(kTab==='summary'&&S.streamLive)h+=liveCard(T);
          if(!KD)return h+`<div class="card">${esc(T.spLoading)}</div>`;
          if(!KD.matches)return h+`<div class="card spempty">${IC.crosshair}<div><b>${esc(T.kiEmptyT)}</b><p>${esc(T.kiEmpty)}</p></div></div>`;
          const n=v=>Number(v).toLocaleString(S.locale),d=v=>v==null?'—':Number(v).toLocaleString(S.locale,{maximumFractionDigits:2});
          const kpi=(icon,label,value,sub)=>`<div class="kpi"><div class="k">${IC[icon]}<span>${esc(label)}</span></div><div class="v num">${value}</div><div class="s" title="${sub?esc(sub):''}">${sub?sub:'&nbsp;'}</div></div>`;
          const sect=(icon,title,sub)=>`<h2 class="kisec">${IC[icon]}<span>${esc(title)}</span>${sub?`<small>${esc(sub)}</small>`:''}</h2>`;
          if(kTab==='summary'){
            const P=KD.periods;
            // This week against the week before: ▲ / ▼ and the difference in percent.
            const trend=P.lastWeek>0?(P.week>=P.lastWeek?`<span class="kup">▲ +${Math.round(100*(P.week-P.lastWeek)/P.lastWeek)}%</span>`:`<span class="kdown">▼ −${Math.round(100*(P.lastWeek-P.week)/P.lastWeek)}%</span>`):'';
            const totalTile=`<div class="kpi kitot">${S.seasonCurrent?`<button type="button" class="kiedit" onclick="openSeasonKills()" title="${esc(T.kiGameEdit)}" aria-label="${esc(T.kiGameEdit)}">__PENCIL__</button>`:''}<div class="k">${IC.crosshair}<span>${esc(KD.game!=null?T.kiGameT:T.kiTotal)}</span></div><div class="v num">${n(KD.game!=null?KD.game:KD.total)}</div><div class="s">${esc(KD.game!=null?fmt(T.kiGameSub,n(KD.seasonCounted)):fmt(T.kiInMatches,n(KD.matches)))}</div></div>`;
            h+=`<p class="spintro">${esc(fmt(T.kiIntro,n(KD.total),n(KD.matches)))}${KD.detailed<KD.matches?' '+esc(fmt(T.kiDetailed,n(KD.detailed))):''}</p>`;
            h+=`<section class="kpis kikpis k4">${totalTile}${kpi('calendar',T.ktToday,n(P.today),esc(fmt(T.kiInMatches,n(P.todayMatches))))}${kpi('calendar-check',T.ktWeek,n(P.week),esc(fmt(T.ktLastWeek,n(P.lastWeek)))+' '+trend)}${kpi('avg',T.kiAvg,d(KD.avg),'')}`
              +`${kpi('skull',T.kiKd,d(KD.kd),esc(fmt(T.kiKdSub,n(KD.deaths))))}${kpi('stopwatch',T.kiPerMin,d(KD.perMin),'')}${kpi('burst',T.kiKnocks,n(KD.knocks),'')}${kpi('repeat',T.ktStreak,n(P.streak),esc(fmt(T.ktStreakBest,n(P.bestStreak))))}`
              +`${kpi('trophy',T.kiBest,KD.best?n(KD.best.n):'—',KD.best?esc(KD.best.label):'')}${kpi('star',T.ktBestDay,P.bestDay?n(P.bestDay.n):'—',P.bestDay?esc(P.bestDay.label):'')}${kpi('target',T.kiLongest,KD.longest?n(KD.longest.n)+' m':'—',KD.longest?esc(KD.longest.label):'')}${kpi('clock',T.kiFirst,KD.firstKill||'—',esc(T.kiFirstSub))}</section>`;
            // The last 30 days, one bar per day.
            const dmax=Math.max(1,...KD.perDay.map(x=>x.kills));
            h+=sect('calendar',T.ktPerDay,'')+`<div class="card kchart"><div class="kbars">${KD.perDay.map((x,i)=>`<div class="kb${i===KD.perDay.length-1?' today':''}" title="${esc(x.day)}: ${n(x.kills)} · ${esc(fmt(T.kiInMatches,n(x.matches)))}"><i style="height:${Math.max(2,Math.round(100*x.kills/dmax))}%"></i>${x.kills?`<b class="num">${n(x.kills)}</b>`:''}</div>`).join('')}</div><div class="kaxis"><span>${esc(KD.perDay[0].label)}</span><span>${esc(T.ktTodayLow)}</span></div></div>`;
            // The eliminations goals (Settings).
            if(KD.goals.length)h+=sect('target',T.ktGoals,'')+`<div class="card lvgoals" style="padding:16px 18px;margin-top:0">${KD.goals.map(g=>`<div class="lvg"><div><span>${esc(g.label)}</span><b class="num${g.done?' ok':''}">${esc(g.text)}</b></div><span class="spk"><i style="width:${g.pct}%${g.done?';background:var(--team)':''}"></i></span></div>`).join('')}</div>`;
            // The live mode, off: its button at the end (on: its card is at the top).
            if(!S.streamLive)h+=sect('play',T.ktLive,'')+liveCard(T);
            return h;
          }
          if(kTab==='matches'){
            const rows=KD.recent.map(m=>`<tr class="kmrow" data-sid="${esc(m.id)}" title="${esc(T.ktOnMap)}" onclick="pendingMatch=this.dataset.sid;setTab('map');openPendingMatch()"><td class="num">${esc(m.when)}</td><td>${esc(m.mode)}</td><td class="num${m.win?' kwin':''}">${esc(m.place)}</td><td class="num r on">${n(m.kills)}</td><td class="num r">${m.knocks==null?'—':n(m.knocks)}</td><td class="num r">${m.squad==null?'—':n(m.squad)}</td><td class="num r">${m.longest==null?'—':n(m.longest)+' m'}</td></tr>`).join('');
            return h+`<div class="card kirank"><table><thead><tr><th>${esc(T.ktDate)}</th><th>${esc(T.ktMode)}</th><th>${esc(T.ktPlace)}</th><th class="r on">${esc(T.kiTotal)}</th><th class="r">${esc(T.kiKnocks)}</th><th class="r">Squad</th><th class="r">${esc(T.ktLongestShort)}</th></tr></thead><tbody>${rows}</tbody></table></div>`;
          }
          // Analysis: the sprites, the squad, then everything else as lists in one panel (shortcuts at the top).
          const jump=[['ka-spr',T.sprites],['ka-sq',T.ktSquad],['ka-det',T.kiMore]];
          h+=`<div class="jump">${jump.map(([id,t])=>`<button type="button" onclick="document.getElementById('${id}').scrollIntoView({behavior:'smooth',block:'start'})">${esc(t)}</button>`).join('')}</div>`;
          h+=`<div id="ka-spr">${sect('spirit',T.sprites,T.kiSpritesSub)}</div>`;
          if(!KD.sprites.length)h+=`<div class="card spempty">${IC.spirit}<div><b>${esc(T.spEmptyT)}</b><p>${esc(T.spEmpty)}</p></div></div>`;
          else{
            const max=Math.max(1,...KD.sprites.map(r=>r.kills));
            h+=`<div class="spgrid">`+KD.sprites.map(r=>`<div class="kpi spc${r.none?' none':''}"><div class="sph"><span class="spi${r.img?' pic':''}">${r.img?`<img src="${r.img}" alt="">`:IC.spirit}</span><div><b>${esc(r.name)}</b></div></div>
              <div class="spn"><span class="v num">${n(r.kills)}</span><span class="s">${esc(T.kiTotal).toLowerCase()} · ${r.share}%</span></div><div class="bar"><i style="width:${Math.round(100*r.kills/max)}%"></i></div>
              <div class="spf"><div><b class="num">${n(r.knocks)}</b><span>${esc(T.kiKnocks).toLowerCase()}</span></div><div><b class="num">${d(r.perMin)}</b><span>${esc(T.spPerMin)}</span></div><div><b class="num">${n(r.matches)}</b><span>${esc(T.matches)}</span></div><div><b class="num">${r.minutes.toLocaleString(S.locale,{maximumFractionDigits:1})}</b><span>min</span></div></div></div>`).join('')+`</div>`;
          }
          h+=`<div id="ka-sq">${sect('team',T.ktSquad,T.kiRankSub)}</div>`+kRanking(T,n,d);
          h+=`<div id="ka-det">${sect('layers',T.kiMore,'')}</div>`;
          const group=(title,sub,rows)=>{const max=Math.max(1,...rows.map(r=>r[1]));return `<div class="kig"><h4>${esc(title)}</h4>${sub?`<div class="kis">${esc(sub)}</div>`:''}
            <ul class="spkl">${rows.length?rows.map(r=>`<li${r[1]?'':' class="z"'}><span>${esc(r[0])}</span><span class="spk"><i style="width:${Math.round(100*r[1]/max)}%"></i></span><b class="num">${r[2]}</b></li>`).join(''):`<li class="z"><span>—</span></li>`}</ul></div>`};
          h+=`<div class="card kidet">`;
          if(KD.detailedKills){
            h+=group(T.kiDistance,fmt(T.kiDistSub,n(KD.withDist)),KD.distance.map(x=>[x.name,x.n,n(x.n)]));
            h+=group(T.kiWho,KD.botsPct+'% bots',[[T.kiPeople,KD.people,n(KD.people)],[T.kiBots,KD.bots,n(KD.bots)]]);
          }
          h+=group(T.kiModes,T.kiAvgShort,KD.modes.map(x=>[x.name+' ('+n(x.matches)+')',x.avg,d(x.avg)]));
          h+=group(T.kiPlaces,T.kiAvgShort,KD.placements.map(x=>[x.name+' ('+n(x.matches)+')',x.avg,d(x.avg)]));
          h+=group(T.kiChests,T.kiChestsSub,KD.chestBuckets.map(x=>[fmt(T.kiChestsN,x.name)+' ('+n(x.matches)+')',x.avg,d(x.avg)]));
          if(KD.detailedKills){
            h+=group(T.kiFirstChest,'',[[T.kiBefore,KD.beforeFirstChest,n(KD.beforeFirstChest)],[T.kiAfter,KD.afterFirstChest,n(KD.afterFirstChest)]]);
            h+=group(T.kiVehicles,KD.inVehicle?fmt(T.kiOf,n(KD.inVehicle),n(KD.detailedKills)):T.kiNoVehicle,KD.vehicles.map(x=>[x.name,x.n,n(x.n)]));
          }
          h+=group(T.kiWeeks,'',KD.weeks.map(x=>[x.label,x.kills,n(x.kills)]));
          return h+'</div>';
        }
        // The live mode (streamers playing with their viewers): off, a button to start it; on, the squad's and the
        // player's eliminations since it started, the live goals, the last match's MVP, the ranking and the OBS page.
        function liveCard(T){
          const L=S.streamLive,n=v=>Number(v).toLocaleString(S.locale),hideMe=!!S.settings.liveHideMe;
          // Optional: the OBS page without the streamer (so that nobody watching compares themselves with them).
          const hideRow=`<div class="lvhide">${row(esc(T.lvHideMe),esc(T.lvHideMeHelp),sw('lvhide',hideMe,'liveHideMe'))}</div>`;
          if(!L)return `<div class="card lvcard off"><span class="lvi">${IC.play}</span><div><b>${esc(T.lvTitle)}</b><p>${esc(T.lvHelp)}</p></div><button class="b main" onclick="api('liveStart')">${esc(T.lvStart)}</button></div><div class="card" style="padding:4px 18px">${hideRow}</div>`;
          const goals=L.goals.map(g=>`<div class="lvg"><div><span>${esc(g.label)}</span><b class="num${g.done?' ok':''}">${esc(g.text)}</b></div><span class="spk"><i style="width:${g.pct}%${g.done?';background:var(--team)':''}"></i></span></div>`).join('');
          const rows=L.rows.map((r,i)=>`<tr${r.you?' class="me"':''}><td class="num">${i+1}</td><td>${r.you?`<b>${esc(r.name)}</b> (${esc(T.kiYou)})${hideMe?` <span class="lvhid">${esc(T.lvHidden)}</span>`:''}`:esc(r.name)}</td><td class="num r on">${n(r.kills)}</td><td class="num r">${n(r.best)}</td><td class="num r">${n(r.matches)}</td></tr>`).join('');
          return `<div class="card lvcard on"><div class="lvhead"><span class="lvdot"></span><div><b>${esc(T.lvTitle)}</b><div class="lvs">${esc(fmt(T.lvSince,L.since,n(L.matches)))}</div></div><span></span><button class="b" onclick="api('copyLivePath')" title="${esc(T.lvObsHelp)}">${IC.layers}${esc(T.lvObs)}</button><button class="b" onclick="api('liveStop')">${esc(T.lvStop)}</button></div>
            <div class="lvnums"><div><b class="num acc">${n(L.squad)}</b><span>${esc(T.lvSquad)}</span></div><div><b class="num">${n(L.mine)}</b><span>${esc(T.lvMine)}</span></div>${L.mvp?`<div class="lvmvp"><span class="tag">MVP</span><b>${esc(L.mvp.name)}</b><span>${esc(T.lvMvp)} · ${n(L.mvp.kills)}</span></div>`:''}</div>
            ${goals?`<div class="lvgoals">${goals}</div>`:''}
            <h4 class="lvrt">${esc(T.lvRank)}</h4>${L.rows.length?`<div class="kirank" style="padding:0"><table><thead><tr><th>#</th><th>${esc(T.kiRankPlayer)}</th><th class="r on">${esc(T.kiTotal)}</th><th class="r">${esc(T.kiRankBest)}</th><th class="r">${esc(T.kiRankTogether)}</th></tr></thead><tbody>${rows}</tbody></table></div>`:`<p class="note">${esc(T.lvEmpty)}</p>`}${hideRow}</div>`;
        }
        // The Career tab's season eliminations: typed in a dialog, removed by saving it empty.
        function openSeasonKills(){
          const T=S.txt,d=$('#dlg'),game=KD&&KD.game!=null?KD.game:S.kills.gameValue;$('#dlgT').textContent=T.kiGameEdit;$('#dlgX').setAttribute('aria-label',T.close);
          $('#dlgB').innerHTML=`<p class="note" style="margin-top:0">${esc(T.kiGameHelp)}</p>
            <div class="actions" style="align-items:center"><input type="number" id="dsk" min="0" step="1" value="${game!=null?game:''}" placeholder="0" style="width:140px"><button class="b main" onclick="saveSeasonKills($('#dsk').value)">${esc(T.save)}</button>${game!=null?`<button class="b" onclick="saveSeasonKills('')">${esc(T.kiGameRemove)}</button>`:''}</div>
            ${KD&&KD.gameSet?`<p class="note">${esc(fmt(T.kiGameWhen,KD.gameSet))}</p>`:''}`;
          if(!d.open)d.showModal();const i=$('#dsk');if(i){i.focus();i.select()}
        }
        async function saveSeasonKills(v){kdKey=null;await api('seasonKills',String(v||''));$('#dlg').close();render(true)}
        // ---- The Infinite tab (Fortnite Infinite): the run of wins in a row, the season best, the matches as an
        // Infinite, the reward track for Infinites eliminated, and the runs one by one.
        let ID=null,idKey=null,idLoading=false;
        async function loadInfinite(key){
          idLoading=true;
          try{const r=await fetch('/api/action',{method:'POST',headers:{'X-Token':TOKEN,'Content-Type':'application/json'},body:JSON.stringify({action:'infiniteData'})});ID=(await r.json()).result;idKey=key}catch(e){}
          idLoading=false;if(tab==='infinite')render(true);
        }
        function infinite(T){
          const key=S.reportStamp+'|'+S.lang+'|'+S.seasonView;
          if(idKey!==key&&!idLoading)loadInfinite(key);
          let h=header(T,'');
          if(!ID)return h+`<div class="card">${esc(T.spLoading)}</div>`;
          if(!ID.hasData)return h+`<div class="card spempty">${IC.infinity}<div><b>${esc(T.infinite)}</b><p>${esc(S.seasonCurrent||S.seasonView==='all'?T.infNoData:T.infNoSeason)}</p></div></div>`;
          const n=v=>Number(v).toLocaleString(S.locale),d=v=>v==null?'—':Number(v).toLocaleString(S.locale,{maximumFractionDigits:2});
          const kpi=(icon,label,value,sub)=>`<div class="kpi"><div class="k">${IC[icon]}<span>${esc(label)}</span></div><div class="v num">${value}</div><div class="s" title="${esc(sub||'')}">${sub?esc(sub):'&nbsp;'}</div></div>`;
          const sect=(icon,title,sub)=>`<h2 class="kisec">${IC[icon]}<span>${esc(title)}</span>${sub?`<small>${esc(sub)}</small>`:''}</h2>`;
          const A=ID.asInfinite,t=ID.track;
          h+=`<p class="spintro">${esc(T.infIntro)}</p>`;
          // The run going on: its level in big, or how to start one.
          h+=`<div class="card infnow"><div class="infbig num${ID.active?'':' off'}">${n(ID.level)}</div><div><b class="ttl" style="font-size:18px">${esc(T.infLevel)}</b><div class="note" style="margin-top:4px">${esc(ID.active?fmt(T.infLevelOn,ID.activeSince)+(ID.levelPartial?' · '+fmt(T.infLevelPartial,n(ID.level)):''):T.infLevelOff)}</div></div></div>`;
          // Up to 5 cards in one row; 6 or 7 (Infinite Showdowns, crowns) in two even rows, the titles left whole.
          const kc=5+(ID.showdowns?1:0)+(ID.crowns!=null?1:0);
          h+=`<section class="kpis kikpis infk${kc>5?' k'+kc:''}" style="margin-top:14px">${kpi('trophy',T.infBest,n(ID.best),ID.gameBest!=null?fmt(T.infBestGame,n(ID.gameBest)):T.infBestOwn)}${kpi('crown',T.infWins,n(ID.wins),fmt(T.kiInMatches,n(ID.matches)))}`
            +`${kpi('infinity',T.infAs,n(A.matches),fmt(T.infAsSub,n(A.wins),n(A.kills)))}${kpi('crosshair',T.infKillsAs,n(A.kills),fmt(T.infKillsAsSub,d(A.avgKills),d(A.avgPlace)))}`
            +`${kpi('flame',T.infInvaded,n(ID.invaded),fmt(T.infInvadedSub,n(ID.invaders)))}${ID.showdowns?kpi('burst',T.infShowdowns,n(ID.showdowns),fmt(T.infShowdownsSub,n(ID.showdownWins),n(ID.showdownInfinites))):''}${ID.crowns!=null?kpi('crown',T.infCrowns,n(ID.crowns),T.infCrownsSub):''}</section>`;
          // The reward track: Infinites eliminated (the game's figure when typed), the next reward, all of them.
          const pct=Math.min(100,Math.round(100*t.n/Math.max(1,t.max)));
          const next=t.next?fmt(T.infTrackNext,t.next.type+(t.next.name?' “'+t.next.name+'”':''),n(t.next.at),n(t.next.left)):T.infTrackDone;
          h+=sect('target',T.infTrack,T.infTrackSub)+`<div class="card kitot inftrack">
            <div class="infn"><b class="num">${n(t.n)}</b><span>/ ${n(t.max)} · ${esc(t.game!=null?fmt(T.infTrackGame,n(t.counted)):T.infTrackCounted)}${t.own!==t.counted?' · '+esc(fmt(T.infTrackOwn,n(t.own))):''}</span></div>
            <div class="bar"><i style="width:${pct}%"></i></div><div class="infnext">${esc(next)}</div><p class="note" style="margin:6px 0 0">${esc(T.infTrackRule)}</p>${t.editable?`<div class="infedit"><button type="button" class="b" onclick="openInfiniteKills()">__PENCIL__${esc(T.infTrackEdit)}</button></div>`:''}
            <ol>${t.rewards.map(r=>`<li class="${r.done?'ok':''}"><b class="num">${n(r.at)}</b><span>${esc(r.type)}${r.name?' · '+esc(r.name):''}</span></li>`).join('')}</ol></div>`;
          // "Win as an Invader" (v44.10): a step per Infinite Level reached since the update; the game's figure when typed.
          const w=ID.winTrack;
          if(w){
            const steps=Array.from({length:w.max},(_,i)=>i+1);
            h+=sect('crown',T.infWinTrack,fmt(T.infWinTrackSub,w.since))+`<div class="card kitot inftrack infwin">
              <div class="infn"><b class="num">${n(w.n)}</b><span>/ ${n(w.max)} · ${esc(w.game!=null?fmt(T.infWinGame,n(w.counted)):T.infWinCounted)}</span></div>
              <div class="infseg">${steps.map(s=>`<i class="${s<=w.n?'ok':''}"></i>`).join('')}</div>
              <p class="note" style="margin:8px 0 0">${esc(T.infWinRule)}</p>${w.editable?`<div class="infedit"><button type="button" class="b" onclick="openInfiniteWins()">__PENCIL__${esc(T.infWinEdit)}</button></div>`:''}
              <ol>${w.rewards.map(r=>`<li class="${r.done?'ok':''}"><b class="num">${n(r.at)}</b><span>${esc(r.type)}${r.name?' · '+esc(r.name):''}</span></li>`).join('')}</ol></div>`;
          }
          // The runs, newest first: their wins, how they ended, and their matches (a win stands out).
          h+=sect('repeat',T.infRuns,T.infRunsSub);
          if(!ID.runs.length)return h+`<div class="card"><p class="note" style="margin:0">${esc(T.infNoRuns)}</p></div>`;
          const kl=esc(T.kiTotal).toLowerCase();
          h+=`<div class="infruns">${ID.runs.map(r=>{
            const end=r.active?T.infRunActive:r.end?fmt(T.infRunEnded,r.end):T.infRunLost;
            const tags=`<span class="tag">${esc(end)}</span>${r.partial?`<span class="tag">${esc(T.infRunPartial)}</span>`:''}${r.anchors?`<span class="tag">${esc(T.infRunAnchor)}${r.anchors>1?' ×'+r.anchors:''}</span>`:''}`;
            return `<div class="card infrun"><div class="infw num">${n(r.wins)}</div><div><b>${esc(r.wins===1?T.infRunWin1:fmt(T.infRunWins,n(r.wins)))}</b> <span class="note">${esc(r.from===r.to?r.from:r.from+' – '+r.to)}</span> ${tags}
              <div class="s">${esc(fmt(T.infRunFacts,n(r.matches),n(r.kills),n(r.chests)))}${r.infinites?' · '+esc(fmt(T.infRunInf,n(r.infinites))):''}</div>
              <div class="infm">${r.games.map(g=>`<span class="${g.win?'w':''}" title="${esc(g.when)}${g.showdown?' · '+esc(T.infShowdownTag):g.infinite?' · '+esc(T.infAsTag):''}">${g.showdown?esc(T.infShowdownTag)+' · ':''}${esc(g.place)} · ${n(g.kills)} ${kl}</span>`).join('')}</div></div></div>`}).join('')}</div>`;
          return h;
        }
        // The reward track's figure, typed from the game (removed by saving it empty).
        function openInfiniteKills(){
          const T=S.txt,dl=$('#dlg'),t=ID&&ID.track,game=t?t.game:null;$('#dlgT').textContent=T.infTrackEdit;$('#dlgX').setAttribute('aria-label',T.close);
          $('#dlgB').innerHTML=`<p class="note" style="margin-top:0">${esc(T.infTrackHelp)}</p>
            <div class="actions" style="align-items:center"><input type="number" id="dik" min="0" step="1" value="${game!=null?game:''}" placeholder="0" style="width:140px"><button class="b main" onclick="saveInfiniteKills($('#dik').value)">${esc(T.save)}</button>${game!=null?`<button class="b" onclick="saveInfiniteKills('')">${esc(T.infTrackRemove)}</button>`:''}</div>
            ${t&&t.gameSet?`<p class="note">${esc(fmt(T.infTrackWhen,t.gameSet))}</p>`:''}`;
          if(!dl.open)dl.showModal();const i=$('#dik');if(i){i.focus();i.select()}
        }
        async function saveInfiniteKills(v){idKey=null;await api('infiniteKills',String(v??''));$('#dlg').close();render(true)}
        // The "Win as an Invader" steps, typed from the game (removed by saving it empty).
        function openInfiniteWins(){
          const T=S.txt,dl=$('#dlg'),w=ID&&ID.winTrack,game=w?w.game:null;$('#dlgT').textContent=T.infWinEdit;$('#dlgX').setAttribute('aria-label',T.close);
          $('#dlgB').innerHTML=`<p class="note" style="margin-top:0">${esc(T.infWinHelp)}</p>
            <div class="actions" style="align-items:center"><input type="number" id="diw" min="0" max="${w?w.max:10}" step="1" value="${game!=null?game:''}" placeholder="0" style="width:140px"><button class="b main" onclick="saveInfiniteWins($('#diw').value)">${esc(T.save)}</button>${game!=null?`<button class="b" onclick="saveInfiniteWins('')">${esc(T.infTrackRemove)}</button>`:''}</div>
            ${w&&w.gameSet?`<p class="note">${esc(fmt(T.infTrackWhen,w.gameSet))}</p>`:''}`;
          if(!dl.open)dl.showModal();const i=$('#diw');if(i){i.focus();i.select()}
        }
        async function saveInfiniteWins(v){idKey=null;await api('infiniteWins',String(v??''));$('#dlg').close();render(true)}
        // The squad's eliminations ranking: period and sort kept in this browser. Rows: [name, you, matches together,
        // eliminations, per match, best match, knocks].
        let kRS=(()=>{try{return localStorage.getItem('cc-krank-sort')||'avg'}catch(e){return 'avg'}})(),kRP=(()=>{try{return localStorage.getItem('cc-krank-per')||'all'}catch(e){return 'all'}})(),kRN=5;
        function setKRank(k,v){if(k==='s')kRS=v;else{kRP=v;kRN=5}try{localStorage.setItem(k==='s'?'cc-krank-sort':'cc-krank-per',v)}catch(e){}render(true)}
        function kRanking(T,n,d){
          const R=KD.ranking,COL={avg:4,k:3,best:5,kn:6,m:2},cols=[['avg',T.kiAvg],['k',T.kiTotal],['best',T.kiRankBest],['kn',T.kiKnocks],['m',T.kiRankTogether]];
          if(!COL[kRS])kRS='avg';if(!R[kRP])kRP='all';
          const rows=R[kRP].slice(),i=COL[kRS];rows.sort((a,b)=>(b[i]-a[i])||(b[3]-a[3])||(b[2]-a[2]));
          const top=rows.length?Math.max(1e-9,rows[0][i]):1,shown=rows.slice(0,kRN);
          const seg=(k,items,cur)=>`<div class="seg">${items.map(([v,t])=>`<button type="button" class="${v===cur?'on':''}" onclick="setKRank('${k}','${v}')">${esc(t)}</button>`).join('')}</div>`;
          let h=`<div class="card kirank"><div class="kirbar">${seg('p',[['all',T.mapAll],['month',T.kiMonth],['week',T.mapWeek]],kRP)}<span></span>${seg('s',cols,kRS)}</div>`;
          if(!rows.length)return h+`<p class="note">${esc(T.kiRankEmpty)}</p></div>`;
          h+=`<table><thead><tr><th>#</th><th>${esc(T.kiRankPlayer)}</th><th></th>${cols.map(([k,t])=>`<th class="r${k===kRS?' on':''}">${esc(t)}</th>`).join('')}</tr></thead><tbody>`;
          shown.forEach((r,j)=>{
            h+=`<tr${r[1]?' class="me"':''}><td class="num">${j<3?`<span class="rank r${j+1}">${R.medals[j]}</span>`:j+1}</td><td>${r[1]?`<b>${esc(r[0])}</b> (${esc(T.kiYou)})`:esc(r[0])}</td><td class="kim"><span class="spk"><i style="width:${Math.max(2,Math.round(100*r[i]/top))}%"></i></span></td>`
              +cols.map(([k])=>`<td class="num r${k===kRS?' on':''}">${k==='avg'?d(r[COL[k]]):n(r[COL[k]])}</td>`).join('')+`</tr>`;
          });
          h+=`</tbody></table>${rows.length>kRN?`<button class="b" style="margin-top:10px" onclick="kRN+=5;render(true)">${esc(T.kiMore5)}</button>`:''}</div>`;
          return h;
        }
        // ---- The Map tab: drawn on a canvas (light even with thousands of chests), its data asked for when the tab opens
        // and again only when the counter rewrote its figures. Wheel: zoom around the pointer; drag: move; points or heat.
        // ?match=last (address of the page): opens the newest match on the map (tests, shortcuts).
        // mapLayer: what the map shows, the chests or the player's eliminations ("kills").
        // ?layer=kills (address of the page): opens on the eliminations (tests, shortcuts).
        let mapLayer=(()=>{if(new URLSearchParams(location.search).get('layer')==='kills')return 'kills';try{return localStorage.getItem('cc-map-layer')==='kills'?'kills':'chests'}catch(e){return 'chests'}})();
        let MD=null,mapStamp=null,mapLang=null,mapImg=null,mapF='all',mapMode='pts',mapView=null,mapLoading=false,mapRaf=0,mapMatch=-1,mapMatchId=null,pendingMatch=new URLSearchParams(location.search).get('match');
        function showMap(T){
          const pane=$('#mapPane'),on=tab==='map';pane.classList.toggle('hidden',!on);
          if(!on)return;
          if(mapLang!==S.lang||!pane.firstChild){mapLang=S.lang;buildMap(T)}
          if(S.reportStamp+'|'+S.seasonView!==mapStamp&&!mapLoading)loadMap();else drawMap();
        }
        function buildMap(T){
          $('#mapPane').innerHTML=`<div class="card mapbox"><div class="mapbar"><div class="seg" id="mapL">${[['chests',IC.chest,T.mapChests],['kills',IC.crosshair,T.kills]].map(([k,i,t])=>`<button type="button" data-l="${k}" class="${k===mapLayer?'on':''}">${i}${esc(t)}</button>`).join('')}</div><div class="seg" id="mapF">${[['all',T.mapAll],['week',T.mapWeek],['last',T.mapLast],['storm',T.mapStorm]].map(([k,t])=>`<button type="button" data-f="${k}" class="${k===mapF?'on':''}">${esc(t)}</button>`).join('')}</div>
            <div class="seg" id="mapM">${[['pts',IC.dots,T.mapPoints],['heat',IC.flame,T.mapHeat]].map(([k,i,t])=>`<button type="button" data-m="${k}" class="${k===mapMode?'on':''}">${i}${esc(t)}</button>`).join('')}</div></div>
            <div class="mapsel"><select id="mapSel" aria-label="${esc(T.mapRoute)}"></select></div>
            <div class="mapcv" id="mapCv"><canvas aria-label="${esc(T.map)}" role="img"></canvas><div class="mapzoom"><button type="button" data-z="1" title="${esc(T.mapZoomIn)}">${IC.plus}</button><button type="button" data-z="-1" title="${esc(T.mapZoomOut)}">${IC.minus}</button><button type="button" data-z="0" title="${esc(T.mapReset)}">${IC.crosshair}</button></div><div class="fempty" id="mapEmpty" style="position:absolute;inset:0;justify-content:center;color:#fff;padding:24px;text-align:center" hidden>${IC.map}<span>${esc(T.mapEmpty)}</span></div></div>
            <div class="maphint"><span>${esc(T.mapHint)}</span><span id="mapSrc"></span></div><div class="mtl" id="mapTl" hidden></div></div>
            <div class="mapside"><div class="card" id="mapMatchCard" hidden></div><div class="card"><div class="mstats" id="mapStats"></div></div><div class="card"><h3 id="mapLegT">${esc(T.mapLegend)}</h3><div class="mleg" id="mapLeg"></div></div><div class="card"><h3 id="mapWhereT">${esc(T.mapWhere)}</h3><ul class="mlist" id="mapPlaces"></ul></div></div>`;
          const seg=(id,attr,set)=>{$(id).onclick=e=>{const b=e.target.closest('button');if(!b)return;set(b.dataset[attr]);$(id).querySelectorAll('button').forEach(x=>x.classList.toggle('on',x===b));drawMap()}};
          seg('#mapF','f',v=>mapF=v);seg('#mapM','m',v=>mapMode=v);
          seg('#mapL','l',v=>{mapLayer=v;try{localStorage.setItem('cc-map-layer',v)}catch(e){}if(v==='kills'&&mapF==='storm'){mapF='all';$('#mapF').querySelectorAll('button').forEach(x=>x.classList.toggle('on',x.dataset.f==='all'))}fillMapSide()});
          $('#mapSel').onchange=e=>selectMatch(+e.target.value);
          const cv=$('#mapCv');
          cv.querySelector('.mapzoom').onclick=e=>{const b=e.target.closest('button');if(!b||!mapView)return;const z=+b.dataset.z;if(z===0)resetView();else zoomAt(z>0?1.5:1/1.5,.5,.5);drawMap()};
          const at=e=>{const r=cv.getBoundingClientRect();return [(e.clientX-r.left)/r.width,(e.clientY-r.top)/r.height]};
          cv.addEventListener('wheel',e=>{if(!mapView)return;e.preventDefault();zoomAt(e.deltaY<0?1.25:.8,...at(e));drawMap()},{passive:false});
          cv.addEventListener('dblclick',e=>{if(!mapView||e.target.closest('.mapzoom'))return;zoomAt(1.8,...at(e));drawMap()});
          let drag=null;
          cv.addEventListener('pointerdown',e=>{if(!mapView||e.target.closest('.mapzoom'))return;drag={x:e.clientX,y:e.clientY,cx:mapView.cx,cy:mapView.cy};cv.setPointerCapture(e.pointerId);cv.classList.add('drag')});
          cv.addEventListener('pointermove',e=>{if(!drag)return;const k=mapView.s/cv.getBoundingClientRect().width;mapView.cx=drag.cx-(e.clientX-drag.x)*k;mapView.cy=drag.cy-(e.clientY-drag.y)*k;clampView();drawMap()});
          const end=()=>{drag=null;cv.classList.remove('drag')};cv.addEventListener('pointerup',end);cv.addEventListener('pointercancel',end);
          new ResizeObserver(()=>drawMap()).observe(cv);
          if(MD)fillMapSide();
        }
        async function loadMap(){
          mapLoading=true;
          try{
            const r=await fetch('/api/action',{method:'POST',headers:{'X-Token':TOKEN,'Content-Type':'application/json'},body:JSON.stringify({action:'mapData'})});
            MD=(await r.json()).result;mapStamp=S.reportStamp+'|'+S.seasonView;
            if(MD.image&&(!mapImg||mapImg.dataset.src!==MD.image)){mapImg=new Image();mapImg.dataset.src=MD.image;mapImg.onload=()=>drawMap();mapImg.src=MD.image}
            mapMatch=mapMatchId?MD.matches.findIndex(m=>m.id===mapMatchId):-1;
            if(!mapView)resetView();
            fillMapSide();drawMap();openPendingMatch();
          }catch(e){}
          mapLoading=false;
        }
        function resetView(){if(MD)mapView={cx:MD.crop[0]+MD.crop[2]/2,cy:MD.crop[1]+MD.crop[2]/2,s:MD.crop[2],a:mapView&&mapView.a}}
        // One match on the map (-1: all): its route, and the view framed on it.
        function selectMatch(i){
          mapMatch=i;mapMatchId=i>=0&&MD.matches[i]?MD.matches[i].id:null;const sel=$('#mapSel');if(sel)sel.value=String(i);
          const pts=i>=0?MD.points.filter(p=>p[4]===i).concat((MD.kills||[]).filter(p=>p[3]===i)):[];
          if(pts.length){const us=pts.map(p=>p[0]),vs=pts.map(p=>p[1]),u0=Math.min(...us),u1=Math.max(...us),v0=Math.min(...vs),v1=Math.max(...vs);mapView={cx:(u0+u1)/2,cy:(v0+v1)/2,s:Math.min(1000,Math.max(90,(Math.max(u1-u0,v1-v0))*1.5)),a:mapView&&mapView.a}}
          else resetView();
          ['#mapF','#mapM'].forEach(id=>{const e=$(id);if(e)e.style.opacity=i>=0?'.45':''});
          fillMatchCard();drawMap();
        }
        function fillMatchCard(){
          const c=$('#mapMatchCard'),T=S.txt;if(!c||!MD)return;
          const m=mapMatch>=0?MD.matches[mapMatch]:null;c.hidden=!m;if(!m){fillTimeline(null);return}
          const pts=MD.points.filter(p=>p[4]===mapMatch).sort((a,b)=>a[5]-b[5]);
          const mmss=t=>Math.floor(t/60)+':'+String(t%60).padStart(2,'0');
          fillTimeline(m);
          c.innerHTML=`<div class="mmh"><h3>${esc(T.mapRoute)}</h3><button class="nclose" title="${esc(T.close)}" onclick="selectMatch(-1)">×</button></div><div class="note" style="margin-bottom:8px">${esc(m.label)}</div>
            <ol class="mroute">${pts.map(p=>`<li><span class="mn" style="background:${esc((MD.kinds[p[2]]||{}).color||'#c9a24f')}">${pts.indexOf(p)+1}</span><span>${esc((MD.kinds[p[2]]||{}).name||'')}</span>${p[3]&4?`<span class="mstorm" title="${esc(T.mapStorm)}">${IC.storm}</span>`:''}<time class="num">${mmss(p[5])}</time></li>`).join('')}</ol>`;
        }
        // The match timeline: the sprites carried as a band, then chests, treasures and the player's events at their minute.
        function fillTimeline(m){
          const el=$('#mapTl'),T=S.txt;if(!el)return;
          if(!m||!m.tl||(!m.tl.chests.length&&!m.tl.ev.length&&!m.tl.spr.length)){el.hidden=true;el.innerHTML='';return}
          const tl=m.tl,dur=Math.max(60,tl.dur),x=t=>Math.min(100,Math.max(0,100*t/dur)).toFixed(2);
          const mmss=t=>Math.floor(t/60)+':'+String(t%60).padStart(2,'0');
          const step=dur>1200?300:dur>600?120:60,ticks=[];for(let t=0;t<=dur;t+=step)ticks.push(t);
          const EV={elim:['crosshair',T.tlElim],knock:['burst',T.tlKnock],downed:['warning',T.tlDowned],death:['skull',T.tlDeath]};
          const spr=tl.spr.map(([a,b,id])=>{const sp=MD.sprites[id]||{name:id};return `<div class="tsp" style="left:${x(a)}%;width:${(x(b)-x(a)).toFixed(2)}%" title="${esc(sp.name)} · ${mmss(a)}–${mmss(b)}">${sp.img?`<img src="${sp.img}" alt="">`:''}<span>${esc(sp.name)}</span></div>`}).join('');
          const chests=tl.chests.map(([t,c,n,d,st])=>`<i class="tc${d?' d':''}${st?' s':''}" style="left:${x(t)}%;--c:${esc(c)}" title="${esc(n)}${d?' · '+esc(T.tlDestroyed):''}${st?' · '+esc(T.mapStorm):''} · ${mmss(t)}"></i>`).join('');
          const tre=tl.tre.map(([t,n])=>`<span class="tt" style="left:${x(t)}%" title="${esc(n)} · ${mmss(t)}">${IC.star}</span>`).join('');
          const ev=tl.ev.map(([t,k])=>{const e=EV[k]||['dots',k];return `<span class="te ${k}" style="left:${x(t)}%" title="${esc(e[1])} · ${mmss(t)}">${IC[e[0]]}</span>`}).join('');
          const legend=[['tc',T.tlChest],['tc d',T.tlDestroyed],['tc s',T.mapStorm]].map(([c,l])=>`<span><i class="${c}"></i>${esc(l)}</span>`).join('')
            +`<span class="tt">${IC.star}${esc(T.treasures)}</span>`+Object.entries(EV).filter(([k])=>tl.ev.some(e=>e[1]===k)).map(([k,[i,l]])=>`<span class="te ${k}">${IC[i]}${esc(l)}</span>`).join('');
          el.hidden=false;
          el.innerHTML=`<h3>${esc(T.tlTitle)}</h3>${tl.spr.length?`<div class="trow tspr">${spr}</div>`:''}<div class="trow tmain"><div class="tline"></div>${chests}</div><div class="trow tev">${tre}${ev}</div>
            <div class="trow tticks">${ticks.map(t=>`<span style="left:${x(t)}%">${mmss(t)}</span>`).join('')}</div><div class="tleg">${legend}</div>`;
        }
        // A match clicked in the report: shown on the map.
        window.addEventListener('message',e=>{if(e.origin===location.origin&&e.data&&e.data.cc==='showMatch'&&S&&!S.perf){pendingMatch=e.data.id;setTab('map');openPendingMatch()}});
        function openPendingMatch(){if(!pendingMatch||!MD)return;const i=pendingMatch==='last'?0:MD.matches.findIndex(m=>m.id===pendingMatch);pendingMatch=null;if(i>=0)selectMatch(i)}
        function clampView(){mapView.cx=Math.min(1000,Math.max(0,mapView.cx));mapView.cy=Math.min(1000,Math.max(0,mapView.cy))}
        // Zoom by f, keeping the point under (px, py) (0..1 of the canvas) where it is.
        function zoomAt(f,px,py){const v=mapView,a=v.a||1,s2=Math.min(1000,Math.max(35,v.s/f)),wx=v.cx-v.s/2+px*v.s,wy=v.cy-v.s*a/2+py*v.s*a;v.cx=wx+s2/2-px*s2;v.cy=wy+s2*a/2-py*s2*a;v.s=s2;clampView()}
        function fillMapSide(){
          const T=S.txt;if(!MD||!$('#mapStats'))return;
          const kl=mapLayer==='kills',places=kl?(MD.killPlaces||[]):MD.places,kills=MD.kills||[];
          const storm=$('#mapF [data-f="storm"]');if(storm)storm.style.display=kl?'none':'';
          $('#mapLegT').textContent=kl?T.kiWho:T.mapLegend;$('#mapWhereT').textContent=kl?T.mapWhereKills:T.mapWhere;
          $('#mapStats').innerHTML=(kl?[[MD.killTotal,T.mapAll],[MD.killWeek,T.mapWeek],[MD.killLast,T.mapLast]]:[[MD.total,T.mapAll],[MD.week,T.mapWeek],[MD.lastCount,T.mapLast]]).map(([n,t])=>`<div><b class="num">${esc(n)}</b><span>${esc(t)}</span></div>`).join('');
          $('#mapLeg').innerHTML=kl?(kills.length?`<span><i style="background:#ff4d4d"></i>${esc(T.kiPeople)} · ${kills.length-(MD.killBots||0)}</span><span><i style="background:#a7b0c0"></i>${esc(T.kiBots)} · ${MD.killBots||0}</span>`:`<span>—</span>`)
            :MD.kinds.length?MD.kinds.map(k=>`<span><i style="background:${esc(k.color)}"></i>${esc(k.name)} · ${k.count}</span>`).join(''):`<span>—</span>`;
          const top=Math.max(1,...places.map(p=>p.n));
          $('#mapPlaces').innerHTML=places.length?places.map(p=>`<li><span>${esc(p.name)}</span><b class="num">${esc(p.count)}</b><span class="mb"><i style="width:${Math.max(3,Math.round(100*p.n/top))}%"></i></span><small>${esc(p.matches)}</small></li>`).join(''):`<li><small>—</small></li>`;
          $('#mapSrc').textContent=(MD.note?MD.note+' · ':'')+(MD.source?T.mapSource+': '+MD.source:'');
          // An older season: its island is gone (the picture is the current map's), a message over it instead.
          const me=$('#mapEmpty');me.querySelector('span').textContent=MD.mapGone?T.mapGone:T.mapEmpty;me.style.background=MD.mapGone?'rgba(8,12,20,.88)':'';
          me.style.display=MD.mapGone||!(kl?kills.length:MD.points.length)?'flex':'none';
          drawMap();
          $('#mapSel').innerHTML=`<option value="-1">${esc(T.mapAllMatches)}</option>`+MD.matches.map((m,i)=>`<option value="${i}" ${i===mapMatch?'selected':''}>${esc(m.label)}</option>`).join('');
          fillMatchCard();
        }
        // The heat colors: from transparent blue to red.
        const HEAT=(()=>{const c=document.createElement('canvas');c.width=256;c.height=1;const g=c.getContext('2d'),gr=g.createLinearGradient(0,0,256,0);[[0,'rgba(43,107,255,0)'],[.2,'#2b6bff'],[.45,'#3ff0a0'],[.7,'#ffe14d'],[1,'#ff3b30']].forEach(([o,col])=>gr.addColorStop(o,col));g.fillStyle=gr;g.fillRect(0,0,256,1);return g.getImageData(0,0,256,1).data})();
        let mapFontAsked=false;
        function drawMap(){if(!mapRaf)mapRaf=requestAnimationFrame(()=>{mapRaf=0;paintMap()})}
        function paintMap(){
          const cv=$('#mapCv');if(!cv||!MD||!mapView||tab!=='map')return;
          const c=cv.querySelector('canvas'),dpr=window.devicePixelRatio||1,W=Math.round(cv.clientWidth*dpr),H=Math.round(cv.clientHeight*dpr);
          if(!W||!H)return;
          if(c.width!==W||c.height!==H){c.width=W;c.height=H}
          // s: width shown (picture units); the height shown follows the canvas' proportions.
          mapView.a=H/W;
          const g=c.getContext('2d'),s=mapView.s,k=W/s,x0=mapView.cx-s/2,y0=mapView.cy-s*mapView.a/2;
          g.setTransform(1,0,0,1,0,0);g.fillStyle='#0d3a5c';g.fillRect(0,0,W,H);
          if(MD.mapGone)return; // an older season: not this island, only the message
          if(mapImg&&mapImg.complete&&mapImg.naturalWidth){g.setTransform(k,0,0,k,-x0*k,-y0*k);g.imageSmoothingQuality='high';g.drawImage(mapImg,0,0,1000,1000);g.setTransform(1,0,0,1,0,0)}
          const kl=mapLayer==='kills'&&mapMatch<0,KILL='#ff4d4d',BOT='#a7b0c0';
          const pts=mapMatch>=0?MD.points.filter(p=>p[4]===mapMatch).sort((a,b)=>a[5]-b[5])
            :kl?(MD.kills||[]).filter(p=>mapF==='all'||p[2]&({week:1,last:2}[mapF]||0))
            :MD.points.filter(p=>mapF==='all'||p[3]&({week:1,last:2,storm:4}[mapF])),X=p=>(p[0]-x0)*k,Y=p=>(p[1]-y0)*k;
          // An elimination: a red disc with a white cross (grey for a bot).
          const killMark=(x,y,r,bot)=>{g.beginPath();g.arc(x,y,r,0,6.2832);g.fillStyle=bot?BOT:KILL;g.fill();g.lineWidth=1.5*dpr;g.strokeStyle='rgba(8,12,20,.9)';g.stroke();g.beginPath();const q=r*.55;g.moveTo(x-q,y-q);g.lineTo(x+q,y+q);g.moveTo(x+q,y-q);g.lineTo(x-q,y+q);g.lineWidth=Math.max(1.5,r*.32);g.strokeStyle='#fff';g.stroke()};
          if(mapMatch>=0){
            // One match: its chests in the order they were opened, joined by its route, numbered.
            g.lineJoin='round';g.lineCap='round';g.beginPath();pts.forEach((p,i)=>i?g.lineTo(X(p),Y(p)):g.moveTo(X(p),Y(p)));
            g.lineWidth=7*dpr;g.strokeStyle='rgba(8,12,20,.75)';g.stroke();g.lineWidth=3*dpr;g.strokeStyle='#ffffff';g.setLineDash([9*dpr,7*dpr]);g.stroke();g.setLineDash([]);
            const r=11*dpr;g.font=`700 ${Math.round(11*dpr)}px Bahnschrift,"Segoe UI",sans-serif`;g.textAlign='center';g.textBaseline='middle';
            pts.forEach((p,i)=>{const x=X(p),y=Y(p);g.beginPath();g.arc(x,y,r,0,6.2832);g.fillStyle=(MD.kinds[p[2]]||{}).color||'#c9a24f';g.fill();g.lineWidth=(p[3]&4?4:2)*dpr;g.strokeStyle=p[3]&4?'#b48cff':'rgba(8,12,20,.9)';g.stroke();g.fillStyle='#0b0f18';g.fillText(String(i+1),x,y+.5*dpr)});
            // And its eliminations, where the player stood.
            (MD.kills||[]).filter(p=>p[3]===mapMatch).forEach(p=>killMark(X(p),Y(p),9*dpr,p[2]&8));
          }else if(kl&&mapMode!=='heat'){
            const r=Math.min(9*dpr,Math.max(5.5*dpr,2.4*k));
            for(const p of pts){const x=X(p),y=Y(p);if(x<-r||y<-r||x>W+r||y>H+r)continue;killMark(x,y,r,p[2]&8)}
          }else if(mapMode==='heat'){
            const R=Math.min(70*dpr,Math.max(12*dpr,20*k)),off=document.createElement('canvas');off.width=W;off.height=H;const o=off.getContext('2d');
            for(const p of pts){const x=X(p),y=Y(p);if(x<-R||y<-R||x>W+R||y>H+R)continue;const gr=o.createRadialGradient(x,y,0,x,y,R);gr.addColorStop(0,'rgba(0,0,0,.28)');gr.addColorStop(1,'rgba(0,0,0,0)');o.fillStyle=gr;o.fillRect(x-R,y-R,2*R,2*R)}
            const img=o.getImageData(0,0,W,H),d=img.data;
            for(let i=3;i<d.length;i+=4){const a=d[i];if(!a)continue;const j=a*4;d[i-3]=HEAT[j];d[i-2]=HEAT[j+1];d[i-1]=HEAT[j+2];d[i]=Math.min(235,40+a*1.7)}
            o.putImageData(img,0,0);g.drawImage(off,0,0);
          }else{
            const r=Math.min(7*dpr,Math.max(3*dpr,1.7*k));g.lineWidth=1.3*dpr;g.strokeStyle='rgba(8,12,20,.85)';
            MD.kinds.forEach((kd,i)=>{g.beginPath();for(const p of pts){if(p[2]!==i)continue;const x=X(p),y=Y(p);if(x<-r||y<-r||x>W+r||y>H+r)continue;g.moveTo(x+r,y);g.arc(x,y,r,0,6.2832)}g.fillStyle=kd.color;g.fill();g.stroke()});
          }
          // The names. The big places (POI): big, Anton, capitals, drawn last so they sit on top. The landmarks (ruins,
          // vaults, a lighthouse...): a dot and a small name under it, only where the name touches neither a big place's
          // name nor another landmark's (else only the dot).
          if(!mapFontAsked){mapFontAsked=true;document.fonts.load('16px Anton').then(()=>drawMap()).catch(()=>{})}
          g.textAlign='center';g.textBaseline='middle';g.lineJoin='round';
          const boxes=[],pad=3*dpr,hit=b=>boxes.some(o=>b.x<o.x+o.w&&o.x<b.x+b.w&&b.y<o.y+o.h&&o.y<b.y+b.h);
          const shown=MD.pois.map(p=>({p,x:(p.u-x0)*k,y:(p.v-y0)*k})).filter(o=>o.x>-140&&o.y>-30&&o.x<W+140&&o.y<H+30);
          const big=shown.filter(o=>o.p.major!==false),small=shown.filter(o=>o.p.major===false);
          const bigFont=`${Math.round(17*dpr)}px Anton,Impact,"Segoe UI",sans-serif`,smallFont=`600 ${Math.round(11*dpr)}px "Segoe UI",system-ui,sans-serif`;
          g.font=bigFont;
          for(const o of big){o.t=o.p.name.toUpperCase();const w=g.measureText(o.t).width;boxes.push({x:o.x-w/2-pad,y:o.y-12*dpr,w:w+2*pad,h:24*dpr})}
          g.font=smallFont;
          for(const o of small){
            g.beginPath();g.arc(o.x,o.y,2.8*dpr,0,6.2832);g.fillStyle='rgba(255,255,255,.9)';g.fill();g.lineWidth=1.3*dpr;g.strokeStyle='rgba(8,12,20,.85)';g.stroke();
            const w=g.measureText(o.p.name).width,b={x:o.x-w/2-pad,y:o.y+4*dpr,w:w+2*pad,h:15*dpr};
            if(hit(b))continue;boxes.push(b);
            g.lineWidth=3*dpr;g.strokeStyle='rgba(8,12,20,.8)';g.strokeText(o.p.name,o.x,o.y+11.5*dpr);g.fillStyle='rgba(255,255,255,.8)';g.fillText(o.p.name,o.x,o.y+11.5*dpr);
          }
          g.font=bigFont;
          for(const o of big){g.lineWidth=5*dpr;g.strokeStyle='rgba(8,12,20,.9)';g.strokeText(o.t,o.x,o.y);g.fillStyle='#fff';g.fillText(o.t,o.x,o.y)}
        }
        // Messages of content.json (a known problem, a fix to install...): above every tab.
        function notices(T){return (S.notices||[]).map(n=>`<div class="card notice ${n.level==='warning'?'warning':''}" role="${n.level==='warning'?'alert':'status'}"><span class="ni" aria-hidden="true">${n.level==='warning'?IC.warning:IC.info}</span><div class="nb">${n.title?`<div class="nt">${esc(n.title)}</div>`:''}<div class="nx">${esc(n.text)}</div>${n.link?`<div class="actions"><button class="b ${n.level==='warning'?'main':''}" onclick="window.open('${esc(n.link)}','_blank')">${esc(T.moreInfo)}</button></div>`:''}</div>${n.level==='info'?`<button class="nclose" title="${esc(T.close)}" aria-label="${esc(T.close)}" onclick="api('dismissNotice','${esc(n.id)}')">×</button>`:''}</div>`).join('')}
        // A progress ring (0..1), with what is written in its middle.
        function ring(p,mid){const r=24,c=2*Math.PI*r;return `<div class="ring"><svg viewBox="0 0 56 56"><circle class="bg" cx="28" cy="28" r="${r}" fill="none" stroke-width="6"/><circle class="fg" cx="28" cy="28" r="${r}" fill="none" stroke-width="6" stroke-linecap="round" stroke-dasharray="${c.toFixed(1)}" stroke-dashoffset="${(c*(1-Math.min(1,Math.max(0,p)))).toFixed(1)}"/></svg><span>${mid}</span></div>`}
        function home(T){
          let h='';
          const o=S.overlay;
          h+=header(T,(o.running?`<button class="b" onclick="api('toggleOverlayVisible')">${IC.eye}${esc(o.visible?T.hideOverlay:T.showOverlay)}</button><button class="b" onclick="api('toggleOverlayLock')">${IC.lock}${esc(o.locked?T.unlock:T.lock)}</button>`:'')+`<button class="b main" onclick="setTab('report')">${IC.chest}${esc(T.openReport)}</button>`);
          if(S.autoClose)h+=`<div class="card notice warning"><span class="ni">${IC.warning}</span><div class="nb"><div class="nt">${esc(S.status.text)}</div><div>${esc(T.autoCloseText)}</div><div class="actions"><button class="b main" onclick="api('keepOpen')">${esc(T.keepOpen)}</button></div></div></div>`;
          if(S.firstRun){const s=S.settings;h+=`<div class="card"><h2 class="in ttl">${esc(T.welcome)}</h2><p style="margin-top:0">${esc(T.welcomeText)}</p>
            <div class="t" style="font-weight:600;margin-top:14px">${esc(T.welcomeQuick)}</div>
            ${row(esc(T.language),'',sel('language',s.language,s.languages))}
            ${row(esc(T.theme),esc(T.themeHelp),sel('theme',s.theme,s.themes))}
            ${s.performanceRecommended?perfRow(T,s,'wpm'):''}
            ${row(esc(T.inGame),esc(T.inGameHelp),sw('wov',S.overlay.show,'showOverlay'))}
            ${s.windowed?row(esc(T.tray),esc(T.trayHelp),sw('wtr',s.minimizeToTray,'minimizeToTray')):''}
            <div class="actions" style="margin-top:12px"><button class="b main" onclick="api('dismissWelcome')">${esc(T.welcomeDone)}</button></div></div>`}
          if(S.progress)h+=`<div class="card"><b>${esc(T.analyzing)} ${S.progress.done} / ${S.progress.total}</b><div class="bar"><i style="width:${Math.round(100*S.progress.done/Math.max(1,S.progress.total))}%"></i></div></div>`;
          if(S.whatsNew&&S.whatsNew.length)h+=`<div class="card"><h2 class="in ttl">${esc(fmt(T.whatsNew,S.version))}</h2><ul>${S.whatsNew.map(n=>`<li>${esc(n)}</li>`).join('')}</ul><button class="b main" onclick="api('dismissWhatsNew')">${esc(T.ok)}</button></div>`;
          if(S.update)h+=`<div class="card"><h2 class="in ttl">${esc(fmt(T.newVersion,S.update.version))}</h2><ul>${S.update.notes.map(n=>`<li>${esc(n)}</li>`).join('')}</ul><button class="b main" onclick="api('installUpdate')">${esc(T.install)}</button></div>`;
          if(S.sessionSummary){const x=S.sessionSummary;h+=`<div class="card sess"><div class="sh"><span class="si">${IC.flag}</span><div style="flex:1"><h2 class="in ttl">${esc(T.sessionOver)}</h2><div class="note">${esc(fmt(T.sessionMinutes,x.minutes))}</div></div><button class="nclose" title="${esc(T.close)}" onclick="api('dismissSession')">×</button></div>
            <div class="sgrid">${[[x.matches,T.matches],[x.chests,T.chestsCap],[x.best,T.bestCap],[x.placement,T.placeCap],[x.treasures,T.treasures],[x.storm,T.stormCap]].map(([v,l])=>`<div><b class="num">${esc(v)}</b><span>${esc(l)}</span></div>`).join('')}</div>
            ${x.records.length?`<div class="srec">${IC.trophy}<span><b>${esc(T.newRecords)}</b> ${x.records.map(esc).join(' · ')}</span></div>`:''}</div>`}
          // The eliminations of the season shown, with those of the last 14 days (today stands out). The pencil: the
          // Career tab's figure, this season only.
          const K=S.kills,sp=K.spark||[],max=Math.max(1,...sp);
          h+=`<section class="hero">${S.seasonCurrent?`<button type="button" class="editbtn" onclick="openSeasonKills()" title="${esc(T.kiGameEdit)}" aria-label="${esc(T.kiGameEdit)}">__PENCIL__</button>`:''}
            <div><div class="k">${IC.crosshair}${esc(S.seasonCurrent?T.kiGameT:T.kiTotal+' · '+(S.seasonName||''))}</div><div class="v num">${esc(K.total)}</div><div class="d"><b>+${esc(K.today)} ${esc(T.today)}</b> · ${esc(K.game?fmt(T.heroKillsGame,K.counted):T.heroKillsSub)}</div></div>
            <div><div class="spark" role="img" aria-label="${esc(T.heroKillsLast14)}">${sp.map((d,i)=>`<i class="${i===sp.length-1?'hi':''}" style="height:${Math.max(3,Math.round(d/max*100))}%" title="${d}"></i>`).join('')}</div><div class="spark-l"><span>${esc(S.sparkFrom)}</span><span>${esc(T.last14)}</span><span>${esc(T.today)}</span></div></div></section>`;
          const kpi=(icon,label,value,sub,edit,foot)=>`<div class="kpi${edit?' kitot':''}">${edit||''}<div class="k">${IC[icon]}<span>${label}</span></div><div class="v num">${value}</div><div class="s">${sub||'&nbsp;'}</div>${foot||''}</div>`;
          // The chests: added by hand only in "All seasons" (what was opened before the counter has no season).
          const chestEdit=S.chestsEditable?`<button type="button" class="kiedit" onclick="openManual()" title="${esc(T.editChests)}" aria-label="${esc(T.editChests)}">__PENCIL__</button>`:'';
          // The Infinite run, the last match, the achievements.
          const lm=S.last,cards=[];
          if(S.infinite)cards.push(`<div class="kpi homeinf" role="button" tabindex="0" onclick="setTab('infinite')" onkeydown="if(event.key==='Enter')setTab('infinite')"><div class="k">${IC.infinity}<span>${esc(T.infHome)}</span></div><div class="v num">${S.infinite.partial?'≥ ':''}${esc(S.infinite.level)}</div><div class="s">${esc(fmt(T.infHomeSub,S.infinite.best,S.infinite.track))}</div></div>`);
          if(lm)cards.push(`<div class="kpi hlast"><div class="k">${IC.last}<span>${esc(T.hLast)}</span></div><div class="hlv"><b class="v num">${esc(lm.place).replace(/[ºª°]/g,m=>`<span class="o">${m}</span>`)}</b><div><div class="hlm">${esc(lm.mode)}</div><div class="hlt"><span class="c">${esc(lm.chests)} ${esc(T.chestsCap)}</span><span class="k2">${esc(K.last)} ${esc(T.kills).toLowerCase()}</span><span>${esc(lm.when)}</span></div></div></div></div>`);
          if(S.achievements)cards.push(`<div class="goal hach">${ring(S.achPct,esc(S.achievements.split(' ')[0]))}<div><div class="t">${esc(T.achievements)}</div><div class="v num">${esc(S.achievements)}</div><div class="ach">${(S.achIcons||[]).map(i=>`<i>${IC[i]||''}</i>`).join('')}</div></div></div>`);
          if(cards.length)h+=`<section class="hrow">${cards.join('')}</section>`;
          // Small lines under the season's chests: the squad total (Overlay setting, inaccurate) and the treasures, when there are any.
          // The squad total is a lower bound (a teammate far away is not in the replay): "251+", the why on hover.
          const foot=(S.squad?`<div class="kf" title="${esc(fmt(T.squadSub,S.squad.team)+' · '+T.inaccurate+': '+T.inaccurateWhy)}">${IC.team}<span><b class="num">${esc(S.squad.total)}+</b> ${esc(T.squadWith)}</span></div>`:'')
            +(S.hasTreasures?`<div class="kf" title="${S.treasureEvery?esc(fmt(T.every,S.treasureEvery)):''}">${IC.star}<span><b class="num">${esc(S.treasures)}</b> ${esc(T.treasures.toLowerCase())}${S.treasureEvery?' · '+esc(fmt(T.every,S.treasureEvery)):''}</span></div>`:'');
          // The chests of the season and of today, the eliminations of today, the wins (the best matches: in their tabs).
          h+=`<section class="kpis">${kpi('chest',esc(T.hChestsSeason),esc(S.total),esc(T.avgShort)+' '+esc(S.average)+(S.manual?' · '+esc(fmt(T.byHand,S.manualText.replace('+',''))):''),chestEdit,foot&&`<div class="kfoot">${foot}</div>`)}
            ${kpi('calendar',esc(T.hChestsToday),esc(S.todayChests),esc(fmt(T.inMatches,S.todayMatches)))}
            ${kpi('crosshair',esc(T.hKillsToday),esc(K.today),esc(fmt(T.inMatches,S.todayMatches)))}
            ${kpi('trophy',esc(T.hWins),esc(S.wins),esc(fmt(T.hWinsSub,S.matches,S.top10)))}</section>`;
          // The goals (Settings): today's and this week's chests.
          const goals=(S.goals||[]).map(g=>`<div class="goal${g.done?' done':''}">${ring(g.pct/100,g.done?IC.check:g.pct+'%')}<div><div class="t">${esc(g.label)}</div><div class="v num">${esc(g.text.replace(' ✓','').replace('/',' / '))}</div><div class="s">${g.done?esc(T.goalDone):esc(fmt(T.goalLeft,g.left))}</div></div></div>`);
          if(goals.length)h+=`<section class="goals">${goals.join('')}</section>`;
          const msi=m=>`<div class="msi${m.done?' done':''}"><span class="msic">${m.img?`<img src="${m.img}" alt="">`:IC[m.icon]}</span><div class="msb"><div class="mst"><span>${esc(m.title)}</span><b class="num">${m.done?IC.check:''}${esc(m.value)} / ${esc(m.target)}</b></div><div class="bar"><i style="width:${m.pct}%"></i></div></div></div>`;
          if(S.dailyMissions&&S.dailyMissions.length)h+=`<section class="card missions"><div class="msh"><h3>${IC.calendar}${esc(T.dailyMissions)}</h3><small>${esc(fmt(T.dailyMissionsHelp,S.dailyMissions.filter(m=>m.done).length,S.dailyMissions.length))}</small></div>${S.dailyMissions.map(msi).join('')}</section>`;
          if(S.missions&&S.missions.length)h+=`<section class="card missions"><div class="msh"><h3>${IC.flag}${esc(T.missions)}</h3><small>${esc(fmt(T.missionsHelp,S.missions.filter(m=>m.done).length,S.missions.length))}</small></div>${S.missions.map(m=>`<div class="msi${m.done?' done':''}"><span class="msic">${m.img?`<img src="${m.img}" alt="">`:IC[m.icon]}</span><div class="msb"><div class="mst"><span>${esc(m.title)}</span><b class="num">${m.done?IC.check:''}${esc(m.value)} / ${esc(m.target)}</b></div><div class="bar"><i style="width:${m.pct}%"></i></div></div></div>`).join('')}</section>`;
          if(!S.update&&S.updatesOn)h+=`<div><button class="b" onclick="api('checkUpdate')">${IC.refresh}${esc(T.checkUpdate)}</button></div>`;
          return h;
        }
        // A card of grouped settings: its icon, title and one line about it, then its rows.
        function scard(icon,title,desc,body,cls){return `<section class="card scard ${cls||''}"><div class="ch">${IC[icon]}<div><h3>${title}</h3>${desc?`<p>${desc}</p>`:''}</div></div>${body}</section>`}
        // The themes as small previews (background, panel, accent) instead of a list.
        const SWATCH={infinito:['#07090d','#13161f','#35D0FF'],pirate:['#101a22','#7a4a1e','#ffd36a'],noite:['#0b1016','#121a24','#f2b84b'],arena:['#0d0b2b','#7a3cff','#ffe14d'],brasil:['#062b1b','#002776','#ffdf00'],neon:['#0e0a1c','#2b0f52','#ff5fd8'],gelo:['#0b1a2b','#0f3c66','#7fd3ff'],lava:['#1c0b07','#6e1a0a','#ff8a3d']};
        function themePicker(s){return `<div class="themes">${s.themes.map(([id,name])=>{const c=SWATCH[id]||['#222','#444','#999'];return `<button type="button" class="theme ${id===s.theme?'on':''}" onclick="api('theme','${esc(id)}')"><i style="background:linear-gradient(135deg,${c[0]} 0 55%,${c[1]} 55%);--b:${c[2]}"></i>${esc(name)}</button>`}).join('')}</div>`}
        function overlay(T){
          const o=S.overlay;
          const look=scard('overlay',esc(T.inGame),esc(T.overlayCardHelp),row(esc(T.showInGame),'',sw('ov',o.show,'showOverlay'))
            +row(esc(T.ovContent),esc(T.ovContentHelp),sel('overlayContent',o.content,[['chests',T.ovChests],['kills',T.kills],['both',T.ovBoth]]))
            +row(esc(T.style),'',sel('overlayStyle',o.style==='stack'?'clean':o.style==='icons'?'hud':o.style,[['hud',T.hud],['clean',T.clean],['classic',T.classic]]))
            +(o.style==='clean'||o.style==='stack'?row(esc(T.stacked),esc(T.stackedHelp),`<label class="switch"><input type="checkbox" ${o.style==='stack'?'checked':''} onchange="api('overlayStyle',this.checked?'stack':'clean')"><span></span></label>`):'')
            +(o.show?row(esc(T.size),'',sel('overlaySize',o.size,o.sizes.map(x=>[x,x+' %'])))+row(esc(T.opacity),'',sel('overlayOpacity',o.opacity,o.opacities.map(x=>[x,x+' %']))):'')
            +row(esc(T.squadToggle)+`<span class="badge" title="${esc(T.inaccurateWhy)}">${esc(T.inaccurate)}</span>`,esc(T.squadHelp),sw('sq',o.squad,'showSquadTotal'))
            +row(esc(T.ovInfinite),esc(T.ovInfiniteHelp),sw('ovinf',o.infinite,'overlayInfinite'))
            +(o.running?`<div class="actions" style="margin-top:12px"><button class="b" onclick="api('toggleOverlayVisible')">${IC.eye}${esc(o.visible?T.hideOverlay:T.showOverlay)}</button><button class="b" onclick="api('toggleOverlayLock')">${IC.lock}${esc(o.locked?T.unlock:T.lock)}</button></div>`:''));
          const keys=scard('keyboard',esc(T.shortcuts),esc(T.shortcutsHelp),`<div class="keys"><div class="key"><span><kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>O</kbd></span><span>${esc(T.scShow)}</span></div><div class="key"><span><kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>L</kbd></span><span>${esc(T.scLock)}</span></div></div>`);
          const preview=scard('eye',esc(T.preview),esc(T.previewHelp),S.perf?`<p class="note">${esc(T.obsPerf)}</p>`:`<div class="stage"><iframe src="/overlay?t=${TOKEN}" title="${esc(T.preview)}" scrolling="no"></iframe></div>`);
          const obs=scard('layers',esc(T.obs),'',S.perf?`<p class="note">${esc(T.obsPerf)}</p>`:`<span class="path">${esc(S.paths.overlay)}</span><p class="note">${esc(T.obsSteps)}</p>
            <div class="actions"><button class="b main" onclick="copyObs()">${esc(copied?T.copied:T.copy)}</button><button class="b" onclick="window.open('/overlay?t='+TOKEN,'_blank')">${esc(T.preview)}</button></div>`);
          return header(T,'')+`<div class="cards"><div style="display:flex;flex-direction:column;gap:16px">${look}${keys}</div><div style="display:flex;flex-direction:column;gap:16px">${preview}${obs}</div></div>`;
        }
        function settings(T){
          const s=S.settings;
          const look=scard('palette',esc(T.grpLook),esc(T.themeHelp),themePicker(s)+row(esc(T.language),'',sel('language',s.language,s.languages))
            +row(esc(T.times),esc(T.timesHelp),sel('timeZone',s.timeZone,[['local',fmt(T.timesLocal,s.localZone)],['utc',T.timesUtc]]))
            +row(esc(T.clock),'',sel('clockFormat',s.clockFormat,[['auto',fmt(T.clockAuto,s.windowsClock==='24'?T.h24:T.h12)],['12',T.clock12],['24',T.clock24]])),'wide lookcard');
          // Goals: chests and eliminations side by side (automatic or fixed, per day and per week), then the live's.
          const num=(act,id,v)=>`<input type="number" class="gnum" id="${id}" min="0" step="1" value="${v||''}" placeholder="0" onchange="saveNum('${act}','${id}',this.value)">`;
          const gcol=(icon,title,auto,autoAct,autoId,d,w,dayAct,dayId,day,weekAct,weekId,week)=>`<div class="gcol"><h4>${IC[icon]}${esc(title)}</h4>`
            +row(esc(T.autoGoals),esc(T.autoGoalsHelp)+(auto?'<br><b>'+esc(d||w?fmt(T.autoGoalsNow,d||'—',w||'—'):T.autoGoalsNone)+'</b>':''),sw(autoId,auto,autoAct))
            +row(esc(auto?T.perDayFallback:T.perDay),'',num(dayAct,dayId,day))
            +row(esc(auto?T.perWeekFallback:T.perWeek),esc(T.fromMonday),num(weekAct,weekId,week))+'</div>';
          const goals=scard('target',esc(T.goals),esc(T.goalsHelp),'<div class="gcols">'
            +gcol('chest',T.ovChests,s.autoGoals,'autoGoals','autog',s.suggestedDaily,s.suggestedWeekly,'dailyGoal','gday',s.dailyGoal,'weeklyGoal','gweek',s.weeklyGoal)
            +gcol('crosshair',T.kills,s.autoKillGoals,'autoKillGoals','autokg',s.suggestedKillDaily,s.suggestedKillWeekly,'killDailyGoal','gkd',s.killDailyGoal,'killWeeklyGoal','gkw',s.killWeeklyGoal)
            +`<div class="gcol gwide"><h4>${IC.play}${esc(T.goalsLive)}</h4><div class="gpair">`
            +row(esc(T.kgLive),esc(T.kgLiveHelp),num('liveKillGoal','gkl',s.liveKillGoal))
            +row(esc(T.kgSquad),esc(T.kgSquadHelp),num('liveSquadKillGoal','gks',s.liveSquadKillGoal))+'</div></div></div>','wide');
          const perf=scard('bolt',esc(T.perf)+(s.performanceRecommended&&!s.performanceMode?`<span class="perfbadge">${esc(T.perfRecommended)}</span>`:''),esc(T.grpPerfHelp),row(esc(T.perfOn),esc(T.perfHelp),sw('pm',s.performanceMode,'performanceMode')));
          const win=s.windowed?scard('window',esc(T.grpWindow),esc(T.grpWindowHelp),row(esc(T.tray),esc(T.trayHelp),sw('tr',s.minimizeToTray,'minimizeToTray'))+row(esc(T.notifs),esc(T.notifsHelp),sw('wn',s.windowsNotifications,'windowsNotifications'))):'';
          const start=scard('power',esc(T.grpStart),esc(T.grpStartHelp),(s.canStartWithFortnite?row(esc(T.withFortnite),esc(T.withFortniteHelp),sw('wf',s.startWithFortnite,'startWithFortnite')):'')
            +row(esc(T.updates),'',sel('updateMode',s.updateMode,[['prompt',T.upPrompt],['auto',T.upAuto],['off',T.upOff]])));
          const replays=scard('folder',esc(T.grpReplays),esc(T.grpReplaysHelp),(S.profiles.length>1?row(esc(T.profile),'',sel('profile',S.profileKey,S.profiles.map(p=>[p.key,p.name+' ('+p.matches+' · '+p.chests+')']))):'')
            +`<div class="row"><div style="flex:1"><div class="t">${esc(T.demos)}</div>${s.demosExists?'':`<div class="h">${esc(T.demosMissing)}</div>`}<div class="actions" style="margin-top:6px"><input type="text" id="demos" value="${esc(s.demos)}" style="flex:1;min-width:0"><button class="b" onclick="api('demosFolder',$('#demos').value)">${esc(T.save)}</button></div></div></div>`);
          const discord=scard('chat','Discord',esc(T.discordHelp),`<div class="row"><div style="flex:1"><div class="t">${esc(T.discordUrl)}</div><div class="actions" style="margin-top:6px"><input type="text" id="dhook" value="${esc(s.discordWebhook)}" placeholder="https://discord.com/api/webhooks/…" style="flex:1;min-width:0"><button class="b" onclick="saveDiscord()">${esc(T.save)}</button><button class="b" onclick="testDiscord()">${esc(T.discordTest)}</button></div>${discordMsg?`<div class="h" style="margin-top:6px">${esc(discordMsg)}</div>`:''}</div></div>`
            +row(esc(T.dReplay),esc(T.dReplayHelp),sel('discordReplay',s.discordReplay,[['off',T.dReplayOff],['wins',T.dReplayWins],['all',T.dReplayAll]]))
            // The alerts, in three groups; the many kills/chests ones with their number.
            +'<div class="dcols">'+[[IC.play,T.dgMatch,[['win',T.dWin,T.dWinHelp],['kills',T.dKills,T.dFrom,'discordKills','dkn',s.discordKills],['chests',T.dChests,T.dFrom,'discordChests','dcn',s.discordChests],['match',T.dEvery,T.dEveryHelp]]],
              [IC.infinity,T.dgRun,[['runUp',T.dRunUp,T.dRunUpHelp],['runEnd',T.dRunEnd,T.dRunEndHelp]]],
              [IC.trophy,T.dgMarks,[['goals',T.dGoals,T.dGoalsHelp],['records',T.dRecords,''],['session',T.dSession,T.dSessionHelp]]]]
              .map(([ic,title,items])=>`<div class="gcol"><h4>${ic}${esc(title)}</h4>`+items.map(([k,t,h,act,id,v])=>{const on=s.discordAlerts.includes(k);
                return row(esc(t),esc(h),(act?`<input type="number" class="gnum dnum" id="${id}" min="1" step="1" value="${v}" onchange="saveNum('${act}','${id}',this.value)">`:'')
                  +`<label class="switch"><input type="checkbox" ${on?'checked':''} onchange="api('discordAlert','${k}='+(this.checked?1:0))"><span></span></label>`)}).join('')+'</div>').join('')+'</div>');
          // Side by side in pairs of about the same height (an odd one out takes the whole width), then Discord across.
          const pairs=[win,start,replays,perf].filter(Boolean);
          if(pairs.length%2)pairs[pairs.length-1]=pairs[pairs.length-1].replace('class="card scard ','class="card scard wide ');
          return header(T,'')+`<div class="cards setgrid">${look}${goals}${pairs.join('')}${discord.replace('class="card scard ','class="card scard wide ')}</div>`;
        }
        function perfRow(T,s,id){return row(esc(T.perf)+(s.performanceRecommended&&!s.performanceMode?`<span class="perfbadge">${esc(T.perfRecommended)}</span>`:''),esc(T.perfHelp),sw(id,s.performanceMode,'performanceMode'))}
        let discordMsg='';
        async function saveDiscord(){const r=await api('discordWebhook',$('#dhook').value);discordMsg=r&&r.error?r.error:S.txt.saved;render(true)}
        async function testDiscord(){discordMsg='…';render(true);const r=await api('discordTest',$('#dhook').value);discordMsg=r&&r.error?r.error:S.txt.discordSent;render(true)}
        // Chests added by hand (and the estimate from the Career matches): p = 's' in the settings, 'd' in the edit box.
        // The box starts empty each time: the number typed is added to what was already added, and each addition can be
        // undone with its cross (issue #27).
        function manualForm(T,p){
          const hist=S.manualHistory||[];
          return `<p class="note" style="margin-top:0">${esc(T.manualHelp)}</p>
            <div class="mtotal">${esc(fmt(T.manualTotal,S.manualText))}</div>
            <div class="actions"><input type="number" id="${p}manual" step="1" placeholder="0" aria-label="${esc(T.manual)}" onkeydown="if(event.key==='Enter')addManual('${p}')"><button class="b main" onclick="addManual('${p}')">${esc(T.addBtn)}</button></div>
            ${S.manualWeek?`<label class="mweek"><input type="checkbox" id="${p}week"><b>${esc(T.thisWeek)}</b><span>${esc(fmt(T.thisWeekHelp,S.manualWeek))}</span></label>`:''}
            ${hist.length?`<ul class="mhist">${hist.map(e=>`<li><b class="num">${esc(e.chests)}</b><span>${esc([e.what,e.when].filter(Boolean).join(' · '))}</span><button type="button" class="mx" title="${esc(T.removeEntry)}" aria-label="${esc(T.removeEntry)}" onclick="removeManual('${p}','${esc(e.id)}')">×</button></li>`).join('')}</ul>`:''}
            <div class="t" style="margin-top:16px;font-weight:600">${esc(T.estimate)}</div><p class="note">${esc(T.estimateHelp)}</p>
            <div class="actions"><input type="number" id="${p}career" min="0" placeholder="${esc(T.career)}" aria-label="${esc(T.career)}"><button class="b" onclick="doEstimate('${p}')">${esc(T.compute)}</button></div>
            <div class="estimate" id="${p}est">${estimate&&estimate.p===p?estimateHtml(T,p):''}</div>`;
        }
        function estimateHtml(T,p){if(estimate.error)return esc(estimate.error);return esc(estimate.text)+`<div class="actions" style="margin-top:8px"><button class="b main" onclick="addEstimate('${p}')">${esc(fmt(T.add,estimate.chestsText))}</button></div>`}
        async function doEstimate(p){const r=await api('estimate',parseInt($('#'+p+'career').value||'0',10));estimate=Object.assign({p},r);const e=$('#'+p+'est');if(e)e.innerHTML=estimateHtml(S.txt,p)}
        async function addManual(p){const i=$('#'+p+'manual'),w=$('#'+p+'week'),n=parseInt(i&&i.value||'0',10);if(!n){if(i)i.focus();return}await api('manualAdd',{chests:n,thisWeek:!!(w&&w.checked)});redrawManual(p)}
        async function addEstimate(p){if(!estimate||estimate.error)return;await api('manualEstimate',{chests:estimate.chests,career:estimate.career});redrawManual(p)}
        async function removeManual(p,id){await api('manualRemove',id);redrawManual(p)}
        // After a change the box stays open, with the new total and history, ready for the next number.
        function redrawManual(p){estimate=null;if(p!=='d'){render(true);return}$('#dlgB').innerHTML=manualForm(S.txt,'d');const i=$('#dmanual');if(i)i.focus()}
        // The edit box of "chests in total" (home tab, and the report's pencil through a message).
        function openManual(){const T=S.txt,d=$('#dlg');estimate=null;$('#dlgT').textContent=T.editChests;$('#dlgB').innerHTML=manualForm(T,'d');$('#dlgX').setAttribute('aria-label',T.close);if(!d.open)d.showModal();const i=$('#dmanual');if(i){i.focus();i.select()}}
        $('#dlgX').onclick=()=>$('#dlg').close();
        $('#wmin').onclick=()=>winBtn('min');$('#wmax').onclick=()=>winBtn('max');$('#wclose').onclick=()=>winBtn('close');
        // A click on the dimmed backdrop closes the box, only when it starts there too: selecting the number with the mouse
        // and releasing the button outside the box must not close it.
        let dlgDownOut=false;
        function dlgOutside(e){const r=$('#dlg').getBoundingClientRect();return e.target.id==='dlg'&&(e.clientX<r.left||e.clientX>r.right||e.clientY<r.top||e.clientY>r.bottom)}
        $('#dlg').addEventListener('pointerdown',e=>{dlgDownOut=dlgOutside(e)});
        $('#dlg').addEventListener('click',e=>{if(dlgDownOut&&dlgOutside(e))$('#dlg').close();dlgDownOut=false});
        window.addEventListener('message',e=>{if(e.origin===location.origin&&e.data&&e.data.cc==='editChests'&&S)openManual()});
        // ---- The season's recap: a 1080 × 1350 picture drawn in the colors of the theme, to save or copy.
        // ?recap=all|season (address of the page): opens the recap once the page has its state (tests, shortcuts).
        setTimeout(()=>{const q=new URLSearchParams(location.search).get('recap');if(q&&S)openRecap(q)},1500);
        async function openRecap(mode){
          const T=S.txt,d=$('#dlg');mode=mode||'all';
          const r=await fetch('/api/action',{method:'POST',headers:{'X-Token':TOKEN,'Content-Type':'application/json'},body:JSON.stringify({action:'recap',value:mode})});
          const R=(await r.json()).result;if(!R)return;
          $('#dlgT').textContent=T.recap;
          $('#dlgB').innerHTML=`<div class="seg" style="margin-bottom:12px">${[['all',T.mapAll],['season',T.rcSeason]].map(([k,t])=>`<button type="button" class="${k===mode?'on':''}" onclick="openRecap('${k}')">${esc(t)}</button>`).join('')}</div><canvas id="recapCv" width="1080" height="1350" style="width:100%;border-radius:12px;display:block"></canvas><div class="actions" style="margin-top:12px"><button class="b main" id="recapSave">${esc(T.recapSave)}</button><button class="b" id="recapCopy">${esc(T.recapCopy)}</button></div>`;
          d.style.width='min(520px,calc(100% - 32px))';
          if(!d.open)d.showModal();
          try{await Promise.all([document.fonts.load('60px "Pirata One"'),document.fonts.load('60px Anton')])}catch(e){}
          await drawRecap($('#recapCv'),R,T);
          $('#recapSave').onclick=()=>{const a=document.createElement('a');a.href=$('#recapCv').toDataURL('image/png');a.download='retrospectiva-baus.png';a.click()};
          $('#recapCopy').onclick=()=>$('#recapCv').toBlob(async b=>{try{await navigator.clipboard.write([new ClipboardItem({'image/png':b})]);$('#recapCopy').textContent=T.copied}catch(e){$('#recapCopy').textContent='—'}});
          d.addEventListener('close',()=>{d.style.width=''},{once:true});
        }
        async function drawRecap(c,R,T){
          const g=c.getContext('2d'),W=c.width,H=c.height,css=n=>getComputedStyle(document.documentElement).getPropertyValue(n).trim();
          const theme=S.settings.theme||'infinito',pirate=theme==='pirate',inf=theme==='infinito',bg=css('--bg')||'#101a22',accent=css(inf?'--accent':'--title')||'#f0c057',ring=css('--ring')||accent;
          const titleFont=pirate?'"Pirata One",serif':inf?'Anton,Impact,sans-serif':'Bahnschrift,"Segoe UI",sans-serif',num='Bahnschrift,"Segoe UI",sans-serif';
          g.fillStyle=bg;g.fillRect(0,0,W,H);
          const glow=g.createRadialGradient(W*.85,0,0,W*.85,0,W);glow.addColorStop(0,accent+'55');glow.addColorStop(1,'transparent');g.fillStyle=glow;g.fillRect(0,0,W,H);
          const rr=(x,y,w,h,r,fill)=>{g.beginPath();g.roundRect(x,y,w,h,r);g.fillStyle=fill;g.fill()};
          g.textBaseline='alphabetic';
          g.fillStyle=accent;g.font=`700 26px ${num}`;g.letterSpacing='6px';g.fillText(T.brand.toUpperCase(),80,110);g.letterSpacing='0px';
          g.fillStyle='#ffffff';g.font=`${pirate||inf?400:700} ${pirate?96:84}px ${titleFont}`;{const t=R.season?T.rcSeasonTitle:T.rcTitle;g.fillText(inf?t.toUpperCase():t,80,210)}
          g.fillStyle='rgba(255,255,255,.65)';g.font=`500 30px "Segoe UI",sans-serif`;g.fillText((R.player?R.player+' · ':'')+R.period,80,262);
          // The total, big.
          rr(80,310,W-160,250,28,'rgba(255,255,255,.07)');
          g.fillStyle=accent;g.font=`700 150px ${num}`;g.fillText(R.total,120,480);
          g.fillStyle='rgba(255,255,255,.8)';g.font=`600 34px "Segoe UI",sans-serif`;g.fillText(T.rcChests,124,530);
          // Eight figures in a grid.
          const cells=[[R.matches,T.matches],[R.average,T.avgShort],[R.best,T.bestCap],[R.bestDay,T.rcBestDay],[R.treasures,T.treasures],[R.storm,T.stormCap],[R.wins,T.rcWins],[R.top10,'Top 10']];
          const cw=(W-160-3*20)/4,ch=150;
          cells.forEach(([v,l],i)=>{const x=80+(i%4)*(cw+20),y=590+Math.floor(i/4)*(ch+20);rr(x,y,cw,ch,22,'rgba(255,255,255,.07)');g.fillStyle='#ffffff';g.font=`700 58px ${num}`;g.fillText(String(v),x+24,y+80);g.fillStyle='rgba(255,255,255,.6)';g.font=`600 22px "Segoe UI",sans-serif`;g.fillText(String(l).toLowerCase(),x+24,y+122)});
          // Lines: favourite landing spot, most found weapon, achievements, streak.
          const lines=[[T.rcLanding,R.landing||'—'],[T.rcSprite,R.sprite||'—'],[T.rcWeapon,R.weapon||'—'],[T.achievements,R.achievements],[T.rcStreak,R.streak]];
          let sprImg=null;if(R.spriteImg){sprImg=new Image();sprImg.src=R.spriteImg;try{await sprImg.decode()}catch(e){sprImg=null}}
          lines.forEach(([l,v],i)=>{const y=950+i*58;if(i===1&&sprImg){g.font=`700 34px "Segoe UI",sans-serif`;const w=g.measureText(String(v)).width;g.drawImage(sprImg,W-80-w-58,y-40,50,50)}g.fillStyle='rgba(255,255,255,.6)';g.font=`600 26px "Segoe UI",sans-serif`;g.fillText(l,80,y);g.fillStyle='#ffffff';g.font=`700 34px "Segoe UI",sans-serif`;g.textAlign='right';g.fillText(String(v),W-80,y);g.textAlign='left';g.fillStyle='rgba(255,255,255,.1)';g.fillRect(80,y+18,W-160,2)});
          g.fillStyle=ring;g.fillRect(80,H-120,90,6);
          g.fillStyle='rgba(255,255,255,.55)';g.font=`600 24px "Segoe UI",sans-serif`;g.fillText('Fortnite · '+T.brand,80,H-70);
        }
        // ---- The collection book as a picture, to save or copy and compare: every look of every sprite out now (got,
        // mastered or missing), or only the missing ones (to show a friend what is left). 1080 wide, as tall as needed.
        let colShareMode='all';
        async function openColShare(mode){
          const T=S.txt,d=$('#dlg'),C=SD&&SD.collection;if(!C)return;colShareMode=mode||colShareMode;
          $('#dlgT').textContent=T.colBook;
          $('#dlgB').innerHTML=`<p class="note" style="margin:0 0 12px">${esc(T.colShareNote)}</p><div class="seg" style="margin-bottom:12px">${[['all',T.colShareAll],['missing',T.colShareMissing]].map(([k,t])=>`<button type="button" class="${k===colShareMode?'on':''}" onclick="openColShare('${k}')">${esc(t)}</button>`).join('')}</div><div style="max-height:60vh;overflow:auto;border-radius:12px"><canvas id="colCv" width="1080" height="1350" style="width:100%;display:block"></canvas></div><div class="actions" style="margin-top:12px"><button class="b main" id="colSave">${esc(T.recapSave)}</button><button class="b" id="colCopy">${esc(T.recapCopy)}</button></div>`;
          d.style.width='min(560px,calc(100% - 32px))';
          if(!d.open)d.showModal();
          try{await Promise.all([document.fonts.load('60px "Pirata One"'),document.fonts.load('60px Anton')])}catch(e){}
          await drawColShare($('#colCv'),C,T,colShareMode);
          $('#colSave').onclick=()=>{const a=document.createElement('a');a.href=$('#colCv').toDataURL('image/png');a.download=colShareMode==='missing'?'elementais-faltando.png':'livro-de-colecao.png';a.click()};
          $('#colCopy').onclick=()=>$('#colCv').toBlob(async b=>{try{await navigator.clipboard.write([new ClipboardItem({'image/png':b})]);$('#colCopy').textContent=T.copied}catch(e){$('#colCopy').textContent='—'}});
          d.addEventListener('close',()=>{d.style.width=''},{once:true});
        }
        async function drawColShare(c,C,T,mode){
          const css=v=>getComputedStyle(document.documentElement).getPropertyValue(v).trim();
          const theme=S.settings.theme||'infinito',pirate=theme==='pirate',inf=theme==='infinito',bg=css('--bg')||'#101a22',accent=css(inf?'--accent':'--title')||'#f0c057',ring=css('--ring')||accent;
          const titleFont=pirate?'"Pirata One",serif':inf?'Anton,Impact,sans-serif':'Bahnschrift,"Segoe UI",sans-serif',num='Bahnschrift,"Segoe UI",sans-serif',ui='"Segoe UI",sans-serif';
          const n=v=>Number(v).toLocaleString(S.locale),gold='#f5c542',missing=mode==='missing';
          const rc=id=>css('--r-'+id)||((C.rarities.find(r=>r.id===id)||{}).color)||accent;
          // The sprites out now, by rarity (as in the book); "missing": only the looks not got yet, and the sprites with some.
          const cards=C.rarities.flatMap(r=>C.cards.filter(x=>x.available&&x.rarity===r.id))
            .map(x=>({x,looks:missing?x.looks.filter(l=>!l.collected&&!l.soon):x.looks.filter(l=>!l.soon)})).filter(o=>o.looks.length);
          // Three columns of cards, each in the shortest one; 3 looks a row in a card.
          const W=1080,M=60,gap=18,cols=3,cw=(W-2*M-(cols-1)*gap)/cols,pad=14,per=3,tg=10,tw=(cw-2*pad-(per-1)*tg)/per,thH=tw+28,head=56;
          const cardH=o=>head+Math.ceil(o.looks.length/per)*(thH+tg)-tg+pad;
          const top=missing?360:560,colY=Array(cols).fill(top);
          const place=cards.map(o=>{const k=colY.indexOf(Math.min(...colY)),y=colY[k];colY[k]+=cardH(o)+gap;return {o,x:M+k*(cw+gap),y,h:cardH(o)}});
          const bodyEnd=cards.length?Math.max(...colY)-gap:top+140;
          c.width=W;c.height=bodyEnd+(missing?110:160);
          const g=c.getContext('2d'),H=c.height;
          const rr=(x,y,w,h,r,fill)=>{g.beginPath();g.roundRect(x,y,w,h,r);g.fillStyle=fill;g.fill()};
          const fit=(text,size,min,weight,font,max)=>{let t=text,s=size;const ok=()=>{g.font=`${weight} ${s}px ${font}`;return g.measureText(t).width<=max};while(!ok()&&s>min)s--;while(!ok()&&t.length>3)t=t.slice(0,-2)+'…';return t};
          g.fillStyle=bg;g.fillRect(0,0,W,H);
          const glow=g.createRadialGradient(W*.85,0,0,W*.85,0,W);glow.addColorStop(0,accent+'55');glow.addColorStop(1,'transparent');g.fillStyle=glow;g.fillRect(0,0,W,H);
          g.textBaseline='alphabetic';g.textAlign='left';
          g.fillStyle=accent;g.font=`700 26px ${num}`;g.letterSpacing='6px';g.fillText(T.brand.toUpperCase(),M,110);g.letterSpacing='0px';
          const title=missing?T.colShareMissingTitle:T.colBook;
          g.fillStyle='#ffffff';g.font=`${pirate||inf?400:700} ${pirate?96:84}px ${titleFont}`;g.fillText(inf?title.toUpperCase():title,M,210);
          g.fillStyle='rgba(255,255,255,.65)';g.font=`500 30px ${ui}`;g.fillText([S.player,S.seasonName].filter(Boolean).join(' · '),M,262);
          if(missing){
            // How many are missing, out of how many.
            g.fillStyle=accent;g.font=`700 44px ${num}`;const left=n(C.forms-C.collected);g.fillText(left,M,322);
            const lw=g.measureText(left).width;g.fillStyle='rgba(255,255,255,.75)';g.font=`600 28px ${ui}`;
            g.fillText(`${T.colFMissing.toLowerCase()} · ${n(C.collected)} / ${n(C.forms)} ${T.colCollected.toLowerCase()}`,M+lw+16,320);
          }else{
            // Progress: the percent big, collected and mastered, then one bar per rarity.
            rr(M,300,W-2*M,220,28,'rgba(255,255,255,.07)');
            g.fillStyle=accent;g.font=`700 120px ${num}`;const pct=n(C.percent)+'%';g.fillText(pct,M+36,440);
            const px=M+36+g.measureText(pct).width+40;
            g.fillStyle='#ffffff';g.font=`700 40px ${num}`;g.fillText(`${n(C.collected)} / ${n(C.forms)}`,px,385);
            g.fillStyle='rgba(255,255,255,.6)';g.font=`600 24px ${ui}`;g.fillText(T.colCollected.toLowerCase(),px,418);
            g.fillStyle=gold;g.font=`700 40px ${num}`;g.fillText(n(C.mastered),px+260,385);
            g.fillStyle='rgba(255,255,255,.6)';g.font=`600 24px ${ui}`;g.fillText(T.colMastered.toLowerCase(),px+260,418);
            const bw=(W-2*M-72-(C.rarities.length-1)*14)/C.rarities.length;
            C.rarities.forEach((r,i)=>{const x=M+36+i*(bw+14),y=470;rr(x,y,bw,10,5,'rgba(255,255,255,.12)');if(r.forms)rr(x,y,Math.max(10,bw*r.collected/r.forms),10,5,rc(r.id));
              g.fillStyle='rgba(255,255,255,.75)';g.font=`600 20px ${ui}`;g.fillText(`${r.name} ${n(r.collected)}/${n(r.forms)}`,x,500)});
          }
          // The pictures of the looks (once each).
          const pics=new Map();
          await Promise.all(place.flatMap(p=>p.o.looks).filter(l=>l.img&&!pics.has(l.img)).map(async l=>{pics.set(l.img,null);const im=new Image();im.src=l.img;try{await im.decode();pics.set(l.img,im)}catch(e){}}));
          const crown=(cx,cy,s)=>{g.beginPath();g.moveTo(cx-s,cy+s*.55);g.lineTo(cx-s,cy-s*.45);g.lineTo(cx-s*.5,cy);g.lineTo(cx,cy-s*.7);g.lineTo(cx+s*.5,cy);g.lineTo(cx+s,cy-s*.45);g.lineTo(cx+s,cy+s*.55);g.closePath();g.fillStyle=gold;g.fill()};
          const check=(cx,cy)=>{g.beginPath();g.moveTo(cx-5,cy);g.lineTo(cx-1.5,cy+4);g.lineTo(cx+5.5,cy-4);g.strokeStyle='#ffffff';g.lineWidth=2.6;g.lineCap='round';g.lineJoin='round';g.stroke()};
          // One card per sprite: its name and looks got, then each look: got (in the rarity's color, ✓), mastered
          // (gold, crown) or missing (grey, dashed).
          for(const {o,x,y,h} of place){
            const s=o.x,col=rc(s.rarity),all=s.collected>=s.outLooks;
            rr(x,y,cw,h,22,'rgba(255,255,255,.06)');
            const grad=g.createLinearGradient(0,y,0,y+80);grad.addColorStop(0,col+'40');grad.addColorStop(1,'transparent');rr(x,y,cw,80,22,grad);
            // The name as big as it fits; a long one without its "Elemental de…" (as the game's short names).
            const nmax=cw-2*pad-62;g.font=`700 17px ${ui}`;
            const nm=g.measureText(s.name).width<=nmax?s.name:s.name.replace(/^(Elemental|Esprit|Espíritu)\s+((de la|del|des|dos|das|du|de|do|da)\s+)?/i,'').replace(/\s+Sprite$/i,'');
            g.textAlign='left';g.fillStyle='#ffffff';g.fillText(fit(nm,24,17,700,ui,nmax),x+pad,y+38);
            g.textAlign='right';g.fillStyle=all?col:'rgba(255,255,255,.85)';g.font=`700 22px ${num}`;g.fillText(`${s.collected}/${s.outLooks}`,x+cw-pad,y+38);
            o.looks.forEach((l,i)=>{
              const tx=x+pad+(i%per)*(tw+tg),ty=y+head+Math.floor(i/per)*(thH+tg);
              if(l.collected){const lg=g.createLinearGradient(0,ty,0,ty+tw);lg.addColorStop(0,col+'77');lg.addColorStop(1,col+'22');rr(tx,ty,tw,tw,14,lg)}
              else rr(tx,ty,tw,tw,14,'rgba(255,255,255,.04)');
              const im=l.img&&pics.get(l.img);
              if(im){const sz=tw-14;if(!l.collected&&!missing){g.filter='grayscale(1)';g.globalAlpha=.3}g.drawImage(im,tx+7,ty+7,sz,sz);g.filter='none';g.globalAlpha=1}
              g.beginPath();g.roundRect(tx+1,ty+1,tw-2,tw-2,13);
              if(l.mastered){g.strokeStyle=gold;g.lineWidth=3;g.stroke()}
              else if(l.collected){g.strokeStyle=col;g.lineWidth=2;g.stroke()}
              else{g.setLineDash([6,5]);g.strokeStyle='rgba(255,255,255,.28)';g.lineWidth=2;g.stroke();g.setLineDash([])}
              if(l.collected){const bx=tx+tw-13,by=ty+13;g.beginPath();g.arc(bx,by,11,0,Math.PI*2);g.fillStyle=l.mastered?'#1a1a1a':col;g.fill();if(l.mastered)crown(bx,by+1,7);else check(bx,by)}
              g.textAlign='center';g.fillStyle=l.collected||missing?'#ffffff':'rgba(255,255,255,.45)';
              g.fillText(fit(l.name,15,12,600,ui,tw+6),tx+tw/2,ty+tw+20);
            });
          }
          g.textAlign='left';
          if(missing&&!cards.length){g.fillStyle=accent;g.font=`700 48px ${num}`;g.fillText(T.colShareDone,M,top+70)}
          // Legend (the whole book) and signature.
          if(!missing){
            const ly=H-100;let lx=M;g.font=`600 22px ${ui}`;
            const item=(draw,t)=>{draw(lx);g.fillStyle='rgba(255,255,255,.7)';g.textAlign='left';g.fillText(t,lx+32,ly+8);lx+=32+g.measureText(t).width+44};
            item(x=>{g.beginPath();g.arc(x+11,ly,11,0,Math.PI*2);g.fillStyle=accent;g.fill();check(x+11,ly)},T.colGot);
            item(x=>{g.beginPath();g.arc(x+11,ly,11,0,Math.PI*2);g.fillStyle='#1a1a1a';g.fill();crown(x+11,ly+1,7)},T.colMasteredLook);
            item(x=>{g.beginPath();g.roundRect(x,ly-11,22,22,6);g.setLineDash([4,3]);g.strokeStyle='rgba(255,255,255,.4)';g.lineWidth=2;g.stroke();g.setLineDash([])},T.colMissingLook);
          }
          g.fillStyle=ring;g.fillRect(M,H-56,90,6);
          g.fillStyle='rgba(255,255,255,.55)';g.font=`600 24px ${ui}`;g.textAlign='right';g.fillText('Fortnite · '+T.brand,W-M,H-46);g.textAlign='left';
        }
        async function copyObs(){await api('copyObsPath');copied=true;render(true);setTimeout(()=>{copied=false;render(true)},2000)}
        function help(T){
          const how=scard('help',esc(T.howTitle),'',`<p>${esc(T.helpText)}</p>`);
          const dataC=scard('folder',esc(T.dataTitle),esc(T.dataHelp),`<span class="path">${esc(S.paths.data)}</span><div class="actions" style="margin-top:10px"><button class="b" onclick="api('openDataFolder')">${IC.folder}${esc(T.dataFolder)}</button>${S.paths.errorLog?`<button class="b" onclick="api('openErrorLog')">${IC.bug}${esc(T.errorLog)}</button>`:''}</div>`);
          const support=scard('chat',esc(T.supportTitle),esc(T.supportHelp),`<div class="actions" style="margin-top:10px"><button class="b" onclick="api('openIssues')">${IC.bug}${esc(T.issue)}</button><button class="b" onclick="api('openRepo')">${IC.report}${esc(T.project)}</button></div>`);
          const remove=S.canUninstall?scard('trash',esc(T.uninstall),esc(T.uninstallHelp),`<div class="actions" style="margin-top:10px"><button class="b danger" onclick="uninstall(false)">${esc(T.uninstallKeep)}</button><button class="b danger" onclick="uninstall(true)">${esc(T.uninstallAll)}</button></div>`):'';
          return header(T,'')+`<div class="cards">${how}${dataC}${support}${remove}</div><p class="note" style="color:var(--muted);text-align:center">${esc(S.settings.windowed?T.footerWindow:T.footer)}</p>`;
        }
        function closedView(){stopped=true;$('#app').innerHTML='<div class="card">'+esc(S.txt.closed)+'</div>';appHtml=null;$('#activityPane').classList.add('hidden');$('#reportPane').classList.add('hidden')}
        async function uninstall(all){if(!confirm(S.txt.uninstallConfirm))return;await api('uninstall',all);closedView()}
        async function quit(){if(!confirm(S.txt.quitConfirm))return;try{await api('quit')}catch(e){}closedView()}
        // Every 2 s (5 s in performance mode), never two at once.
        refresh(true);(function loop(){setTimeout(()=>refresh(false).finally(loop),S&&S.perf?5000:2000)})();
        </script></body></html>
        """;
}
