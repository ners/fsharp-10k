namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5843 =
    | Foo of Foo5842
    | Bar

[<RequireQualifiedAccess>]
module Foo5843 =
    let foo: Foo5843 = Foo5843.Foo Foo5842.foo

    let tryGetFoo (foo: Foo5843) : Foo5842 option =
        match foo with
        | Foo5843.Foo foo -> Some foo
        | Foo5843.Bar -> None
