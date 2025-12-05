namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6558 =
    | Foo of Foo6557
    | Bar

[<RequireQualifiedAccess>]
module Foo6558 =
    let foo: Foo6558 = Foo6558.Foo Foo6557.foo

    let tryGetFoo (foo: Foo6558) : Foo6557 option =
        match foo with
        | Foo6558.Foo foo -> Some foo
        | Foo6558.Bar -> None
