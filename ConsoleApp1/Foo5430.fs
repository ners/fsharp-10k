namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5430 =
    | Foo of Foo5429
    | Bar

[<RequireQualifiedAccess>]
module Foo5430 =
    let foo: Foo5430 = Foo5430.Foo Foo5429.foo

    let tryGetFoo (foo: Foo5430) : Foo5429 option =
        match foo with
        | Foo5430.Foo foo -> Some foo
        | Foo5430.Bar -> None
