namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3540 =
    | Foo of Foo3539
    | Bar

[<RequireQualifiedAccess>]
module Foo3540 =
    let foo: Foo3540 = Foo3540.Foo Foo3539.foo

    let tryGetFoo (foo: Foo3540) : Foo3539 option =
        match foo with
        | Foo3540.Foo foo -> Some foo
        | Foo3540.Bar -> None
