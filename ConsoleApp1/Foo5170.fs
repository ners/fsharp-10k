namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5170 =
    | Foo of Foo5169
    | Bar

[<RequireQualifiedAccess>]
module Foo5170 =
    let foo: Foo5170 = Foo5170.Foo Foo5169.foo

    let tryGetFoo (foo: Foo5170) : Foo5169 option =
        match foo with
        | Foo5170.Foo foo -> Some foo
        | Foo5170.Bar -> None
