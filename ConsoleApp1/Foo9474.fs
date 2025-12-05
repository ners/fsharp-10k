namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9474 =
    | Foo of Foo9473
    | Bar

[<RequireQualifiedAccess>]
module Foo9474 =
    let foo: Foo9474 = Foo9474.Foo Foo9473.foo

    let tryGetFoo (foo: Foo9474) : Foo9473 option =
        match foo with
        | Foo9474.Foo foo -> Some foo
        | Foo9474.Bar -> None
