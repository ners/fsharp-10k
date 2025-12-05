namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo605 =
    | Foo of Foo604
    | Bar

[<RequireQualifiedAccess>]
module Foo605 =
    let foo: Foo605 = Foo605.Foo Foo604.foo

    let tryGetFoo (foo: Foo605) : Foo604 option =
        match foo with
        | Foo605.Foo foo -> Some foo
        | Foo605.Bar -> None
