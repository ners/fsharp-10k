namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6449 =
    | Foo of Foo6448
    | Bar

[<RequireQualifiedAccess>]
module Foo6449 =
    let foo: Foo6449 = Foo6449.Foo Foo6448.foo

    let tryGetFoo (foo: Foo6449) : Foo6448 option =
        match foo with
        | Foo6449.Foo foo -> Some foo
        | Foo6449.Bar -> None
