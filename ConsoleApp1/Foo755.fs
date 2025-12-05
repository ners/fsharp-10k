namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo755 =
    | Foo of Foo754
    | Bar

[<RequireQualifiedAccess>]
module Foo755 =
    let foo: Foo755 = Foo755.Foo Foo754.foo

    let tryGetFoo (foo: Foo755) : Foo754 option =
        match foo with
        | Foo755.Foo foo -> Some foo
        | Foo755.Bar -> None
