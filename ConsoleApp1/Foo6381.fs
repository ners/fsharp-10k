namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6381 =
    | Foo of Foo6380
    | Bar

[<RequireQualifiedAccess>]
module Foo6381 =
    let foo: Foo6381 = Foo6381.Foo Foo6380.foo

    let tryGetFoo (foo: Foo6381) : Foo6380 option =
        match foo with
        | Foo6381.Foo foo -> Some foo
        | Foo6381.Bar -> None
