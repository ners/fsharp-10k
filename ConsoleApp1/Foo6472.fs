namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6472 =
    | Foo of Foo6471
    | Bar

[<RequireQualifiedAccess>]
module Foo6472 =
    let foo: Foo6472 = Foo6472.Foo Foo6471.foo

    let tryGetFoo (foo: Foo6472) : Foo6471 option =
        match foo with
        | Foo6472.Foo foo -> Some foo
        | Foo6472.Bar -> None
