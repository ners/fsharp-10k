namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6510 =
    | Foo of Foo6509
    | Bar

[<RequireQualifiedAccess>]
module Foo6510 =
    let foo: Foo6510 = Foo6510.Foo Foo6509.foo

    let tryGetFoo (foo: Foo6510) : Foo6509 option =
        match foo with
        | Foo6510.Foo foo -> Some foo
        | Foo6510.Bar -> None
