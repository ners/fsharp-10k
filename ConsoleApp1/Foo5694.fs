namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5694 =
    | Foo of Foo5693
    | Bar

[<RequireQualifiedAccess>]
module Foo5694 =
    let foo: Foo5694 = Foo5694.Foo Foo5693.foo

    let tryGetFoo (foo: Foo5694) : Foo5693 option =
        match foo with
        | Foo5694.Foo foo -> Some foo
        | Foo5694.Bar -> None
