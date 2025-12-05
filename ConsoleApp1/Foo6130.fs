namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6130 =
    | Foo of Foo6129
    | Bar

[<RequireQualifiedAccess>]
module Foo6130 =
    let foo: Foo6130 = Foo6130.Foo Foo6129.foo

    let tryGetFoo (foo: Foo6130) : Foo6129 option =
        match foo with
        | Foo6130.Foo foo -> Some foo
        | Foo6130.Bar -> None
