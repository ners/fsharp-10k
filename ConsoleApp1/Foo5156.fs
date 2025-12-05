namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5156 =
    | Foo of Foo5155
    | Bar

[<RequireQualifiedAccess>]
module Foo5156 =
    let foo: Foo5156 = Foo5156.Foo Foo5155.foo

    let tryGetFoo (foo: Foo5156) : Foo5155 option =
        match foo with
        | Foo5156.Foo foo -> Some foo
        | Foo5156.Bar -> None
