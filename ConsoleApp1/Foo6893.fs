namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6893 =
    | Foo of Foo6892
    | Bar

[<RequireQualifiedAccess>]
module Foo6893 =
    let foo: Foo6893 = Foo6893.Foo Foo6892.foo

    let tryGetFoo (foo: Foo6893) : Foo6892 option =
        match foo with
        | Foo6893.Foo foo -> Some foo
        | Foo6893.Bar -> None
