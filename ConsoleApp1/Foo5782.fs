namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5782 =
    | Foo of Foo5781
    | Bar

[<RequireQualifiedAccess>]
module Foo5782 =
    let foo: Foo5782 = Foo5782.Foo Foo5781.foo

    let tryGetFoo (foo: Foo5782) : Foo5781 option =
        match foo with
        | Foo5782.Foo foo -> Some foo
        | Foo5782.Bar -> None
