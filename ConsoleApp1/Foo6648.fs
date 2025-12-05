namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6648 =
    | Foo of Foo6647
    | Bar

[<RequireQualifiedAccess>]
module Foo6648 =
    let foo: Foo6648 = Foo6648.Foo Foo6647.foo

    let tryGetFoo (foo: Foo6648) : Foo6647 option =
        match foo with
        | Foo6648.Foo foo -> Some foo
        | Foo6648.Bar -> None
