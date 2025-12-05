namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1421 =
    | Foo of Foo1420
    | Bar

[<RequireQualifiedAccess>]
module Foo1421 =
    let foo: Foo1421 = Foo1421.Foo Foo1420.foo

    let tryGetFoo (foo: Foo1421) : Foo1420 option =
        match foo with
        | Foo1421.Foo foo -> Some foo
        | Foo1421.Bar -> None
