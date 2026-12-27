mergeInto(LibraryManager.library, {

  ShowAdvInMainScene1 : function() {
    ysdk.adv.showFullscreenAdv({
      callbacks: {
        onClose: function(wasShown) {
          SendMessage("GameManager1", "ReloadScene");
        },
        onError: function(error) {
          // some action on error
        }
      }
    })
  },

  PlayAgainScene1 : function() {
    ysdk.adv.showFullscreenAdv({
      callbacks: {
        onClose: function(wasShown) {
          SendMessage("MathProblems", "PlayAgain");
        },
        onError: function(error) {
          // some action on error
        }
      }
    })
  },

  PlayAgainScene2 : function() {
    ysdk.adv.showFullscreenAdv({
      callbacks: {
        onClose: function(wasShown) {
          SendMessage("MathProblems1", "PlayAgain");
        },
        onError: function(error) {
          // some action on error
        }
      }
    })
  },

  PlayAgainScene3 : function() {
    ysdk.adv.showFullscreenAdv({
      callbacks: {
        onClose: function(wasShown) {
          SendMessage("MathProblems2", "PlayAgain");
        },
        onError: function(error) {
          // some action on error
        }
      }
    })
  },

  ChooseLevelScene1 : function() {
    ysdk.adv.showFullscreenAdv({
      callbacks: {
        onClose: function(wasShown) {
          SendMessage("ChoiseLevel", "OpenScene1");
        },
        onError: function(error) {
          // some action on error
        }
      }
    })
  },

  ChooseLevelScene2 : function() {
    ysdk.adv.showFullscreenAdv({
      callbacks: {
        onClose: function(wasShown) {
          SendMessage("ChoiseLevel", "OpenScene2");
        },
        onError: function(error) {
          // some action on error
        }
      }
    })
  },

  ChooseLevelScene3 : function() {
    ysdk.adv.showFullscreenAdv({
      callbacks: {
        onClose: function(wasShown) {
          SendMessage("ChoiseLevel", "OpenScene3");
        },
        onError: function(error) {
          // some action on error
        }
      }
    })
  },

  InitializeLang: function() {
    if (window.ysdk) {
      SendMessage('Language', 'SetLanguage', window.ysdk.environment.i18n.lang);
    } else {
      console.error('Yandex SDK не инициализирован');
    }
  },

});