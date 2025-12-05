namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3509 =
    | Foo of Foo3508
    | Bar

[<RequireQualifiedAccess>]
module Foo3509 =
    let foo: Foo3509 = Foo3509.Foo Foo3508.foo

    let tryGetFoo (foo: Foo3509) : Foo3508 option =
        match foo with
        | Foo3509.Foo foo -> Some foo
        | Foo3509.Bar -> None
