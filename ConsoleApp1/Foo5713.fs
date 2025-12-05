namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5713 =
    | Foo of Foo5712
    | Bar

[<RequireQualifiedAccess>]
module Foo5713 =
    let foo: Foo5713 = Foo5713.Foo Foo5712.foo

    let tryGetFoo (foo: Foo5713) : Foo5712 option =
        match foo with
        | Foo5713.Foo foo -> Some foo
        | Foo5713.Bar -> None
