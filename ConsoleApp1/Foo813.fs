namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo813 =
    | Foo of Foo812
    | Bar

[<RequireQualifiedAccess>]
module Foo813 =
    let foo: Foo813 = Foo813.Foo Foo812.foo

    let tryGetFoo (foo: Foo813) : Foo812 option =
        match foo with
        | Foo813.Foo foo -> Some foo
        | Foo813.Bar -> None
