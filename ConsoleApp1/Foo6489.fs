namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6489 =
    | Foo of Foo6488
    | Bar

[<RequireQualifiedAccess>]
module Foo6489 =
    let foo: Foo6489 = Foo6489.Foo Foo6488.foo

    let tryGetFoo (foo: Foo6489) : Foo6488 option =
        match foo with
        | Foo6489.Foo foo -> Some foo
        | Foo6489.Bar -> None
