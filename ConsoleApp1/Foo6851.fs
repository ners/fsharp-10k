namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6851 =
    | Foo of Foo6850
    | Bar

[<RequireQualifiedAccess>]
module Foo6851 =
    let foo: Foo6851 = Foo6851.Foo Foo6850.foo

    let tryGetFoo (foo: Foo6851) : Foo6850 option =
        match foo with
        | Foo6851.Foo foo -> Some foo
        | Foo6851.Bar -> None
