namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5045 =
    | Foo of Foo5044
    | Bar

[<RequireQualifiedAccess>]
module Foo5045 =
    let foo: Foo5045 = Foo5045.Foo Foo5044.foo

    let tryGetFoo (foo: Foo5045) : Foo5044 option =
        match foo with
        | Foo5045.Foo foo -> Some foo
        | Foo5045.Bar -> None
