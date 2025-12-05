namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9192 =
    | Foo of Foo9191
    | Bar

[<RequireQualifiedAccess>]
module Foo9192 =
    let foo: Foo9192 = Foo9192.Foo Foo9191.foo

    let tryGetFoo (foo: Foo9192) : Foo9191 option =
        match foo with
        | Foo9192.Foo foo -> Some foo
        | Foo9192.Bar -> None
