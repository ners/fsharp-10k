namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3758 =
    | Foo of Foo3757
    | Bar

[<RequireQualifiedAccess>]
module Foo3758 =
    let foo: Foo3758 = Foo3758.Foo Foo3757.foo

    let tryGetFoo (foo: Foo3758) : Foo3757 option =
        match foo with
        | Foo3758.Foo foo -> Some foo
        | Foo3758.Bar -> None
