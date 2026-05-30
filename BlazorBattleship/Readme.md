## Tailwinds CSS

install tailwindcs clio
```pwsh
npm install tailwindcss @tailwindcss/cli
```

Add file wwwroot\tailwinds.css with the following content:
```css
@import "tailwindcss";
```

Run the following command at this level to start teh tailwinds compiler.
```pwsh
npx @tailwindcss/cli --cmd .. -i .\BlazorBattleship\wwwroot\tailwinds.css -o .\BlazorBattleship\wwwroot\style.css --watch
```