namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2123 =
    | Foo of Foo2122
    | Bar

[<RequireQualifiedAccess>]
module Foo2123 =
    let foo: Foo2123 = Foo2123.Foo Foo2122.foo

    let tryGetFoo (foo: Foo2123) : Foo2122 option =
        match foo with
        | Foo2123.Foo foo -> Some foo
        | Foo2123.Bar -> None
