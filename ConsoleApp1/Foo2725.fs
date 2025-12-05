namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2725 =
    | Foo of Foo2724
    | Bar

[<RequireQualifiedAccess>]
module Foo2725 =
    let foo: Foo2725 = Foo2725.Foo Foo2724.foo

    let tryGetFoo (foo: Foo2725) : Foo2724 option =
        match foo with
        | Foo2725.Foo foo -> Some foo
        | Foo2725.Bar -> None
