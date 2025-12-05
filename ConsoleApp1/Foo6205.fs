namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6205 =
    | Foo of Foo6204
    | Bar

[<RequireQualifiedAccess>]
module Foo6205 =
    let foo: Foo6205 = Foo6205.Foo Foo6204.foo

    let tryGetFoo (foo: Foo6205) : Foo6204 option =
        match foo with
        | Foo6205.Foo foo -> Some foo
        | Foo6205.Bar -> None
