namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6380 =
    | Foo of Foo6379
    | Bar

[<RequireQualifiedAccess>]
module Foo6380 =
    let foo: Foo6380 = Foo6380.Foo Foo6379.foo

    let tryGetFoo (foo: Foo6380) : Foo6379 option =
        match foo with
        | Foo6380.Foo foo -> Some foo
        | Foo6380.Bar -> None
