namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3725 =
    | Foo of Foo3724
    | Bar

[<RequireQualifiedAccess>]
module Foo3725 =
    let foo: Foo3725 = Foo3725.Foo Foo3724.foo

    let tryGetFoo (foo: Foo3725) : Foo3724 option =
        match foo with
        | Foo3725.Foo foo -> Some foo
        | Foo3725.Bar -> None
