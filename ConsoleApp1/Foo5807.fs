namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5807 =
    | Foo of Foo5806
    | Bar

[<RequireQualifiedAccess>]
module Foo5807 =
    let foo: Foo5807 = Foo5807.Foo Foo5806.foo

    let tryGetFoo (foo: Foo5807) : Foo5806 option =
        match foo with
        | Foo5807.Foo foo -> Some foo
        | Foo5807.Bar -> None
