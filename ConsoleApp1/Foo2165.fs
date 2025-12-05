namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2165 =
    | Foo of Foo2164
    | Bar

[<RequireQualifiedAccess>]
module Foo2165 =
    let foo: Foo2165 = Foo2165.Foo Foo2164.foo

    let tryGetFoo (foo: Foo2165) : Foo2164 option =
        match foo with
        | Foo2165.Foo foo -> Some foo
        | Foo2165.Bar -> None
