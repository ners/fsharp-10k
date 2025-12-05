namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6585 =
    | Foo of Foo6584
    | Bar

[<RequireQualifiedAccess>]
module Foo6585 =
    let foo: Foo6585 = Foo6585.Foo Foo6584.foo

    let tryGetFoo (foo: Foo6585) : Foo6584 option =
        match foo with
        | Foo6585.Foo foo -> Some foo
        | Foo6585.Bar -> None
