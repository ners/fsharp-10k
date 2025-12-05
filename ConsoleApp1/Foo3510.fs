namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3510 =
    | Foo of Foo3509
    | Bar

[<RequireQualifiedAccess>]
module Foo3510 =
    let foo: Foo3510 = Foo3510.Foo Foo3509.foo

    let tryGetFoo (foo: Foo3510) : Foo3509 option =
        match foo with
        | Foo3510.Foo foo -> Some foo
        | Foo3510.Bar -> None
