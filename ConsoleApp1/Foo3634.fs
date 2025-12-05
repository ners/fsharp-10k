namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3634 =
    | Foo of Foo3633
    | Bar

[<RequireQualifiedAccess>]
module Foo3634 =
    let foo: Foo3634 = Foo3634.Foo Foo3633.foo

    let tryGetFoo (foo: Foo3634) : Foo3633 option =
        match foo with
        | Foo3634.Foo foo -> Some foo
        | Foo3634.Bar -> None
