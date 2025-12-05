namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6045 =
    | Foo of Foo6044
    | Bar

[<RequireQualifiedAccess>]
module Foo6045 =
    let foo: Foo6045 = Foo6045.Foo Foo6044.foo

    let tryGetFoo (foo: Foo6045) : Foo6044 option =
        match foo with
        | Foo6045.Foo foo -> Some foo
        | Foo6045.Bar -> None
