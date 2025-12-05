namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3717 =
    | Foo of Foo3716
    | Bar

[<RequireQualifiedAccess>]
module Foo3717 =
    let foo: Foo3717 = Foo3717.Foo Foo3716.foo

    let tryGetFoo (foo: Foo3717) : Foo3716 option =
        match foo with
        | Foo3717.Foo foo -> Some foo
        | Foo3717.Bar -> None
