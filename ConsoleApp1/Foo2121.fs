namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2121 =
    | Foo of Foo2120
    | Bar

[<RequireQualifiedAccess>]
module Foo2121 =
    let foo: Foo2121 = Foo2121.Foo Foo2120.foo

    let tryGetFoo (foo: Foo2121) : Foo2120 option =
        match foo with
        | Foo2121.Foo foo -> Some foo
        | Foo2121.Bar -> None
