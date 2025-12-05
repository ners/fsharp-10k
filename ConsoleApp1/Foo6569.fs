namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6569 =
    | Foo of Foo6568
    | Bar

[<RequireQualifiedAccess>]
module Foo6569 =
    let foo: Foo6569 = Foo6569.Foo Foo6568.foo

    let tryGetFoo (foo: Foo6569) : Foo6568 option =
        match foo with
        | Foo6569.Foo foo -> Some foo
        | Foo6569.Bar -> None
