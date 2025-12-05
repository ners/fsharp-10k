namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6527 =
    | Foo of Foo6526
    | Bar

[<RequireQualifiedAccess>]
module Foo6527 =
    let foo: Foo6527 = Foo6527.Foo Foo6526.foo

    let tryGetFoo (foo: Foo6527) : Foo6526 option =
        match foo with
        | Foo6527.Foo foo -> Some foo
        | Foo6527.Bar -> None
