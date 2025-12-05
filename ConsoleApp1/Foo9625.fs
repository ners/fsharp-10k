namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9625 =
    | Foo of Foo9624
    | Bar

[<RequireQualifiedAccess>]
module Foo9625 =
    let foo: Foo9625 = Foo9625.Foo Foo9624.foo

    let tryGetFoo (foo: Foo9625) : Foo9624 option =
        match foo with
        | Foo9625.Foo foo -> Some foo
        | Foo9625.Bar -> None
