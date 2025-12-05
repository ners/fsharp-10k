namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3558 =
    | Foo of Foo3557
    | Bar

[<RequireQualifiedAccess>]
module Foo3558 =
    let foo: Foo3558 = Foo3558.Foo Foo3557.foo

    let tryGetFoo (foo: Foo3558) : Foo3557 option =
        match foo with
        | Foo3558.Foo foo -> Some foo
        | Foo3558.Bar -> None
