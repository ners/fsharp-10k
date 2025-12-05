namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3690 =
    | Foo of Foo3689
    | Bar

[<RequireQualifiedAccess>]
module Foo3690 =
    let foo: Foo3690 = Foo3690.Foo Foo3689.foo

    let tryGetFoo (foo: Foo3690) : Foo3689 option =
        match foo with
        | Foo3690.Foo foo -> Some foo
        | Foo3690.Bar -> None
