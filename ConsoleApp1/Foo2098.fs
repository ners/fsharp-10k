namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2098 =
    | Foo of Foo2097
    | Bar

[<RequireQualifiedAccess>]
module Foo2098 =
    let foo: Foo2098 = Foo2098.Foo Foo2097.foo

    let tryGetFoo (foo: Foo2098) : Foo2097 option =
        match foo with
        | Foo2098.Foo foo -> Some foo
        | Foo2098.Bar -> None
