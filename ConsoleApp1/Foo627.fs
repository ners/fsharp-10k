namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo627 =
    | Foo of Foo626
    | Bar

[<RequireQualifiedAccess>]
module Foo627 =
    let foo: Foo627 = Foo627.Foo Foo626.foo

    let tryGetFoo (foo: Foo627) : Foo626 option =
        match foo with
        | Foo627.Foo foo -> Some foo
        | Foo627.Bar -> None
