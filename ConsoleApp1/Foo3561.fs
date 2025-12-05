namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3561 =
    | Foo of Foo3560
    | Bar

[<RequireQualifiedAccess>]
module Foo3561 =
    let foo: Foo3561 = Foo3561.Foo Foo3560.foo

    let tryGetFoo (foo: Foo3561) : Foo3560 option =
        match foo with
        | Foo3561.Foo foo -> Some foo
        | Foo3561.Bar -> None
