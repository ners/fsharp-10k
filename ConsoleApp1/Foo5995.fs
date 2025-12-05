namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5995 =
    | Foo of Foo5994
    | Bar

[<RequireQualifiedAccess>]
module Foo5995 =
    let foo: Foo5995 = Foo5995.Foo Foo5994.foo

    let tryGetFoo (foo: Foo5995) : Foo5994 option =
        match foo with
        | Foo5995.Foo foo -> Some foo
        | Foo5995.Bar -> None
