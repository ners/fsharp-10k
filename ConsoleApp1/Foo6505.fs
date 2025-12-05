namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6505 =
    | Foo of Foo6504
    | Bar

[<RequireQualifiedAccess>]
module Foo6505 =
    let foo: Foo6505 = Foo6505.Foo Foo6504.foo

    let tryGetFoo (foo: Foo6505) : Foo6504 option =
        match foo with
        | Foo6505.Foo foo -> Some foo
        | Foo6505.Bar -> None
