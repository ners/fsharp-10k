namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5441 =
    | Foo of Foo5440
    | Bar

[<RequireQualifiedAccess>]
module Foo5441 =
    let foo: Foo5441 = Foo5441.Foo Foo5440.foo

    let tryGetFoo (foo: Foo5441) : Foo5440 option =
        match foo with
        | Foo5441.Foo foo -> Some foo
        | Foo5441.Bar -> None
