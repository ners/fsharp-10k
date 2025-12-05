namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6051 =
    | Foo of Foo6050
    | Bar

[<RequireQualifiedAccess>]
module Foo6051 =
    let foo: Foo6051 = Foo6051.Foo Foo6050.foo

    let tryGetFoo (foo: Foo6051) : Foo6050 option =
        match foo with
        | Foo6051.Foo foo -> Some foo
        | Foo6051.Bar -> None
