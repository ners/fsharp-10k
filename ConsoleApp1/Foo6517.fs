namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6517 =
    | Foo of Foo6516
    | Bar

[<RequireQualifiedAccess>]
module Foo6517 =
    let foo: Foo6517 = Foo6517.Foo Foo6516.foo

    let tryGetFoo (foo: Foo6517) : Foo6516 option =
        match foo with
        | Foo6517.Foo foo -> Some foo
        | Foo6517.Bar -> None
