namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6222 =
    | Foo of Foo6221
    | Bar

[<RequireQualifiedAccess>]
module Foo6222 =
    let foo: Foo6222 = Foo6222.Foo Foo6221.foo

    let tryGetFoo (foo: Foo6222) : Foo6221 option =
        match foo with
        | Foo6222.Foo foo -> Some foo
        | Foo6222.Bar -> None
