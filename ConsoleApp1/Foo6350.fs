namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6350 =
    | Foo of Foo6349
    | Bar

[<RequireQualifiedAccess>]
module Foo6350 =
    let foo: Foo6350 = Foo6350.Foo Foo6349.foo

    let tryGetFoo (foo: Foo6350) : Foo6349 option =
        match foo with
        | Foo6350.Foo foo -> Some foo
        | Foo6350.Bar -> None
