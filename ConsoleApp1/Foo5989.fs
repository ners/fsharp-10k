namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5989 =
    | Foo of Foo5988
    | Bar

[<RequireQualifiedAccess>]
module Foo5989 =
    let foo: Foo5989 = Foo5989.Foo Foo5988.foo

    let tryGetFoo (foo: Foo5989) : Foo5988 option =
        match foo with
        | Foo5989.Foo foo -> Some foo
        | Foo5989.Bar -> None
