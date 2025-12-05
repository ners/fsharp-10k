namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5472 =
    | Foo of Foo5471
    | Bar

[<RequireQualifiedAccess>]
module Foo5472 =
    let foo: Foo5472 = Foo5472.Foo Foo5471.foo

    let tryGetFoo (foo: Foo5472) : Foo5471 option =
        match foo with
        | Foo5472.Foo foo -> Some foo
        | Foo5472.Bar -> None
