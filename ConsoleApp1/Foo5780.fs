namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5780 =
    | Foo of Foo5779
    | Bar

[<RequireQualifiedAccess>]
module Foo5780 =
    let foo: Foo5780 = Foo5780.Foo Foo5779.foo

    let tryGetFoo (foo: Foo5780) : Foo5779 option =
        match foo with
        | Foo5780.Foo foo -> Some foo
        | Foo5780.Bar -> None
