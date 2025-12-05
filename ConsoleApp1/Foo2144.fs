namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2144 =
    | Foo of Foo2143
    | Bar

[<RequireQualifiedAccess>]
module Foo2144 =
    let foo: Foo2144 = Foo2144.Foo Foo2143.foo

    let tryGetFoo (foo: Foo2144) : Foo2143 option =
        match foo with
        | Foo2144.Foo foo -> Some foo
        | Foo2144.Bar -> None
