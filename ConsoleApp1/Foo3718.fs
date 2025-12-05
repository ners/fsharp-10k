namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3718 =
    | Foo of Foo3717
    | Bar

[<RequireQualifiedAccess>]
module Foo3718 =
    let foo: Foo3718 = Foo3718.Foo Foo3717.foo

    let tryGetFoo (foo: Foo3718) : Foo3717 option =
        match foo with
        | Foo3718.Foo foo -> Some foo
        | Foo3718.Bar -> None
