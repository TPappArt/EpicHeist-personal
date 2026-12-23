// The comic between loading and the game, see Assets/WebGLTemplates/EpicHeist/comic.js.
// On a page without it there is nothing to wait for.
mergeInto(LibraryManager.library, {
  ComicPlay: function () {
    if (window.EpicHeistComic) window.EpicHeistComic.play();
  },
  ComicIsDone: function () {
    return !window.EpicHeistComic || window.EpicHeistComic.isDone() ? 1 : 0;
  }
});
