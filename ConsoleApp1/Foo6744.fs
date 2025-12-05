namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6744 =
    | Foo of Foo6743
    | Bar

[<RequireQualifiedAccess>]
module Foo6744 =
    let foo: Foo6744 = Foo6744.Foo Foo6743.foo

    let tryGetFoo (foo: Foo6744) : Foo6743 option =
        match foo with
        | Foo6744.Foo foo -> Some foo
        | Foo6744.Bar -> None
