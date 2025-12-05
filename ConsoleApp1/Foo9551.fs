namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9551 =
    | Foo of Foo9550
    | Bar

[<RequireQualifiedAccess>]
module Foo9551 =
    let foo: Foo9551 = Foo9551.Foo Foo9550.foo

    let tryGetFoo (foo: Foo9551) : Foo9550 option =
        match foo with
        | Foo9551.Foo foo -> Some foo
        | Foo9551.Bar -> None
