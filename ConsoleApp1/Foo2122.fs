namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2122 =
    | Foo of Foo2121
    | Bar

[<RequireQualifiedAccess>]
module Foo2122 =
    let foo: Foo2122 = Foo2122.Foo Foo2121.foo

    let tryGetFoo (foo: Foo2122) : Foo2121 option =
        match foo with
        | Foo2122.Foo foo -> Some foo
        | Foo2122.Bar -> None
