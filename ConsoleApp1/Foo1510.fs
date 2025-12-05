namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1510 =
    | Foo of Foo1509
    | Bar

[<RequireQualifiedAccess>]
module Foo1510 =
    let foo: Foo1510 = Foo1510.Foo Foo1509.foo

    let tryGetFoo (foo: Foo1510) : Foo1509 option =
        match foo with
        | Foo1510.Foo foo -> Some foo
        | Foo1510.Bar -> None
