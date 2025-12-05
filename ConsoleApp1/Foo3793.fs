namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3793 =
    | Foo of Foo3792
    | Bar

[<RequireQualifiedAccess>]
module Foo3793 =
    let foo: Foo3793 = Foo3793.Foo Foo3792.foo

    let tryGetFoo (foo: Foo3793) : Foo3792 option =
        match foo with
        | Foo3793.Foo foo -> Some foo
        | Foo3793.Bar -> None
