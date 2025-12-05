namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1472 =
    | Foo of Foo1471
    | Bar

[<RequireQualifiedAccess>]
module Foo1472 =
    let foo: Foo1472 = Foo1472.Foo Foo1471.foo

    let tryGetFoo (foo: Foo1472) : Foo1471 option =
        match foo with
        | Foo1472.Foo foo -> Some foo
        | Foo1472.Bar -> None
