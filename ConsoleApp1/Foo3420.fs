namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3420 =
    | Foo of Foo3419
    | Bar

[<RequireQualifiedAccess>]
module Foo3420 =
    let foo: Foo3420 = Foo3420.Foo Foo3419.foo

    let tryGetFoo (foo: Foo3420) : Foo3419 option =
        match foo with
        | Foo3420.Foo foo -> Some foo
        | Foo3420.Bar -> None
