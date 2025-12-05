namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5994 =
    | Foo of Foo5993
    | Bar

[<RequireQualifiedAccess>]
module Foo5994 =
    let foo: Foo5994 = Foo5994.Foo Foo5993.foo

    let tryGetFoo (foo: Foo5994) : Foo5993 option =
        match foo with
        | Foo5994.Foo foo -> Some foo
        | Foo5994.Bar -> None
