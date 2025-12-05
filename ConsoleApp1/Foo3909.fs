namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3909 =
    | Foo of Foo3908
    | Bar

[<RequireQualifiedAccess>]
module Foo3909 =
    let foo: Foo3909 = Foo3909.Foo Foo3908.foo

    let tryGetFoo (foo: Foo3909) : Foo3908 option =
        match foo with
        | Foo3909.Foo foo -> Some foo
        | Foo3909.Bar -> None
