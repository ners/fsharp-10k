namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3807 =
    | Foo of Foo3806
    | Bar

[<RequireQualifiedAccess>]
module Foo3807 =
    let foo: Foo3807 = Foo3807.Foo Foo3806.foo

    let tryGetFoo (foo: Foo3807) : Foo3806 option =
        match foo with
        | Foo3807.Foo foo -> Some foo
        | Foo3807.Bar -> None
