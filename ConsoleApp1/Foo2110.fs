namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2110 =
    | Foo of Foo2109
    | Bar

[<RequireQualifiedAccess>]
module Foo2110 =
    let foo: Foo2110 = Foo2110.Foo Foo2109.foo

    let tryGetFoo (foo: Foo2110) : Foo2109 option =
        match foo with
        | Foo2110.Foo foo -> Some foo
        | Foo2110.Bar -> None
