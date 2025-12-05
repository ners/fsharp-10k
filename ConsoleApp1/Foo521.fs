namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo521 =
    | Foo of Foo520
    | Bar

[<RequireQualifiedAccess>]
module Foo521 =
    let foo: Foo521 = Foo521.Foo Foo520.foo

    let tryGetFoo (foo: Foo521) : Foo520 option =
        match foo with
        | Foo521.Foo foo -> Some foo
        | Foo521.Bar -> None
