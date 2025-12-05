namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3759 =
    | Foo of Foo3758
    | Bar

[<RequireQualifiedAccess>]
module Foo3759 =
    let foo: Foo3759 = Foo3759.Foo Foo3758.foo

    let tryGetFoo (foo: Foo3759) : Foo3758 option =
        match foo with
        | Foo3759.Foo foo -> Some foo
        | Foo3759.Bar -> None
