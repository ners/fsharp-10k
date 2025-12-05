namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3657 =
    | Foo of Foo3656
    | Bar

[<RequireQualifiedAccess>]
module Foo3657 =
    let foo: Foo3657 = Foo3657.Foo Foo3656.foo

    let tryGetFoo (foo: Foo3657) : Foo3656 option =
        match foo with
        | Foo3657.Foo foo -> Some foo
        | Foo3657.Bar -> None
