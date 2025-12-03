namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9192 = Foo of Foo9191 | Bar

[<RequireQualifiedAccess>]
module Foo9192 =
    let foo: Foo9192 = Foo9192.Foo Foo9191.foo
