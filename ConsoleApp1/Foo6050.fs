namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6050 =
    | Foo of Foo6049
    | Bar

[<RequireQualifiedAccess>]
module Foo6050 =
    let foo: Foo6050 = Foo6050.Foo Foo6049.foo

    let tryGetFoo (foo: Foo6050) : Foo6049 option =
        match foo with
        | Foo6050.Foo foo -> Some foo
        | Foo6050.Bar -> None
