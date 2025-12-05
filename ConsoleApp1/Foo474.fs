namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo474 =
    | Foo of Foo473
    | Bar

[<RequireQualifiedAccess>]
module Foo474 =
    let foo: Foo474 = Foo474.Foo Foo473.foo

    let tryGetFoo (foo: Foo474) : Foo473 option =
        match foo with
        | Foo474.Foo foo -> Some foo
        | Foo474.Bar -> None
