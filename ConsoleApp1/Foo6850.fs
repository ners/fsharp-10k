namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6850 =
    | Foo of Foo6849
    | Bar

[<RequireQualifiedAccess>]
module Foo6850 =
    let foo: Foo6850 = Foo6850.Foo Foo6849.foo

    let tryGetFoo (foo: Foo6850) : Foo6849 option =
        match foo with
        | Foo6850.Foo foo -> Some foo
        | Foo6850.Bar -> None
