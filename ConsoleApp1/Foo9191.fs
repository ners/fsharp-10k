namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9191 = Foo of Foo9190 | Bar

[<RequireQualifiedAccess>]
module Foo9191 =
    let foo: Foo9191 = Foo9191.Foo Foo9190.foo
