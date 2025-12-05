namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3635 =
    | Foo of Foo3634
    | Bar

[<RequireQualifiedAccess>]
module Foo3635 =
    let foo: Foo3635 = Foo3635.Foo Foo3634.foo

    let tryGetFoo (foo: Foo3635) : Foo3634 option =
        match foo with
        | Foo3635.Foo foo -> Some foo
        | Foo3635.Bar -> None
