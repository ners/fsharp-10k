namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5902 =
    | Foo of Foo5901
    | Bar

[<RequireQualifiedAccess>]
module Foo5902 =
    let foo: Foo5902 = Foo5902.Foo Foo5901.foo

    let tryGetFoo (foo: Foo5902) : Foo5901 option =
        match foo with
        | Foo5902.Foo foo -> Some foo
        | Foo5902.Bar -> None
