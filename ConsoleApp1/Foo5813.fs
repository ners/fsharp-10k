namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5813 =
    | Foo of Foo5812
    | Bar

[<RequireQualifiedAccess>]
module Foo5813 =
    let foo: Foo5813 = Foo5813.Foo Foo5812.foo

    let tryGetFoo (foo: Foo5813) : Foo5812 option =
        match foo with
        | Foo5813.Foo foo -> Some foo
        | Foo5813.Bar -> None
