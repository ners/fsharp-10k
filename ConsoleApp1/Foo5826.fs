namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5826 =
    | Foo of Foo5825
    | Bar

[<RequireQualifiedAccess>]
module Foo5826 =
    let foo: Foo5826 = Foo5826.Foo Foo5825.foo

    let tryGetFoo (foo: Foo5826) : Foo5825 option =
        match foo with
        | Foo5826.Foo foo -> Some foo
        | Foo5826.Bar -> None
