namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6462 =
    | Foo of Foo6461
    | Bar

[<RequireQualifiedAccess>]
module Foo6462 =
    let foo: Foo6462 = Foo6462.Foo Foo6461.foo

    let tryGetFoo (foo: Foo6462) : Foo6461 option =
        match foo with
        | Foo6462.Foo foo -> Some foo
        | Foo6462.Bar -> None
