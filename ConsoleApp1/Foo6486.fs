namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6486 =
    | Foo of Foo6485
    | Bar

[<RequireQualifiedAccess>]
module Foo6486 =
    let foo: Foo6486 = Foo6486.Foo Foo6485.foo

    let tryGetFoo (foo: Foo6486) : Foo6485 option =
        match foo with
        | Foo6486.Foo foo -> Some foo
        | Foo6486.Bar -> None
