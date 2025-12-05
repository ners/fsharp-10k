namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3794 =
    | Foo of Foo3793
    | Bar

[<RequireQualifiedAccess>]
module Foo3794 =
    let foo: Foo3794 = Foo3794.Foo Foo3793.foo

    let tryGetFoo (foo: Foo3794) : Foo3793 option =
        match foo with
        | Foo3794.Foo foo -> Some foo
        | Foo3794.Bar -> None
