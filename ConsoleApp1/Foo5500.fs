namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5500 =
    | Foo of Foo5499
    | Bar

[<RequireQualifiedAccess>]
module Foo5500 =
    let foo: Foo5500 = Foo5500.Foo Foo5499.foo

    let tryGetFoo (foo: Foo5500) : Foo5499 option =
        match foo with
        | Foo5500.Foo foo -> Some foo
        | Foo5500.Bar -> None
