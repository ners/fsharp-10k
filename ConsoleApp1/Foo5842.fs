namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5842 =
    | Foo of Foo5841
    | Bar

[<RequireQualifiedAccess>]
module Foo5842 =
    let foo: Foo5842 = Foo5842.Foo Foo5841.foo

    let tryGetFoo (foo: Foo5842) : Foo5841 option =
        match foo with
        | Foo5842.Foo foo -> Some foo
        | Foo5842.Bar -> None
