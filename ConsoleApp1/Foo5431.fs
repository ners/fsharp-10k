namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5431 =
    | Foo of Foo5430
    | Bar

[<RequireQualifiedAccess>]
module Foo5431 =
    let foo: Foo5431 = Foo5431.Foo Foo5430.foo

    let tryGetFoo (foo: Foo5431) : Foo5430 option =
        match foo with
        | Foo5431.Foo foo -> Some foo
        | Foo5431.Bar -> None
