namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5988 =
    | Foo of Foo5987
    | Bar

[<RequireQualifiedAccess>]
module Foo5988 =
    let foo: Foo5988 = Foo5988.Foo Foo5987.foo

    let tryGetFoo (foo: Foo5988) : Foo5987 option =
        match foo with
        | Foo5988.Foo foo -> Some foo
        | Foo5988.Bar -> None
