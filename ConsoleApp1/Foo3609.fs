namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3609 =
    | Foo of Foo3608
    | Bar

[<RequireQualifiedAccess>]
module Foo3609 =
    let foo: Foo3609 = Foo3609.Foo Foo3608.foo

    let tryGetFoo (foo: Foo3609) : Foo3608 option =
        match foo with
        | Foo3609.Foo foo -> Some foo
        | Foo3609.Bar -> None
