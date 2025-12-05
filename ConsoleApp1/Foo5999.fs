namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5999 =
    | Foo of Foo5998
    | Bar

[<RequireQualifiedAccess>]
module Foo5999 =
    let foo: Foo5999 = Foo5999.Foo Foo5998.foo

    let tryGetFoo (foo: Foo5999) : Foo5998 option =
        match foo with
        | Foo5999.Foo foo -> Some foo
        | Foo5999.Bar -> None
