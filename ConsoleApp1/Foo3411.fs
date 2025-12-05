namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3411 =
    | Foo of Foo3410
    | Bar

[<RequireQualifiedAccess>]
module Foo3411 =
    let foo: Foo3411 = Foo3411.Foo Foo3410.foo

    let tryGetFoo (foo: Foo3411) : Foo3410 option =
        match foo with
        | Foo3411.Foo foo -> Some foo
        | Foo3411.Bar -> None
