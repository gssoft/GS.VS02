Чтобы посмотреть имя (URL) удалённого репозитория, ==введи в терминале внутри папки проекта==:

bash

```
git remote -v
```

Используйте код с осторожностью.

Она покажет все подключённые удалённые репозитории и их адреса для `fetch` и `push`. [[1](https://ru.hexlet.io/qna/git/questions/kak-posmotret-k-kakomu-repozitoriyu-podklyuchen-git), [2](https://purpleschool.ru/knowledge-base/git/remote/v)]

Другие полезные команды

- `git remote get-url origin` — выведет только ссылку для `origin`.

- `git remote show origin` — покажет подробности: адрес, ветку по умолчанию и связи веток (нужен интернет).

- `git remote` — выведет только названия подключённых remotes (например, `origin` или `upstream`). [[1](https://labex.io/ru/tutorials/git-how-to-check-if-a-git-remote-exists-560072), [2](https://purpleschool.ru/knowledge-base/git/remote/v), [3](https://ru.hexlet.io/qna/git/questions/kak-posmotret-k-kakomu-repozitoriyu-podklyuchen-git)]

Если ты хотел привязать новый репозиторий

Тогда команда выглядит так:

bash

```
git remote add origin <ссылка_на_репозиторий>
```

Используйте код с осторожностью.

А если адрес уже был задан, но нужно его поменять:

bash

```
git remote set-url origin <новая_ссылка_на_репозиторий>
```

Используйте код с осторожностью.

[[1](https://www.reddit.com/r/github/comments/c35oo8/how_do_i_find_my_remote_name/?tl=ru), [2](https://ru.hexlet.io/qna/git/questions/kak-posmotret-k-kakomu-repozitoriyu-podklyuchen-git)]

Что именно вывела команда **git remote -v** (или какая возникла **ошибка**), чтобы я помог разобраться с привязкой или адресом репозитория?

$ git remote show origin
* remote origin
  Fetch URL: https://github.com/gssoft/GS.VS02.git
  Push  URL: https://github.com/gssoft/GS.VS02.git
  HEAD branch: main
  Remote branch:
    main tracked
  Local branch configured for 'git pull':
    main merges with remote main
  Local ref configured for 'git push':
    main pushes to main (up to date)

Administrator@WIN-JCJHGC94KVS MINGW64 /d/projects/vs02/2606 (main)
$ git remote -v
origin  https://github.com/gssoft/GS.VS02.git (fetch)
origin  https://github.com/gssoft/GS.VS02.git (push)

Reffs
https://purpleschool.ru/knowledge-base/git/remote/v
