namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2044 =
    | Foo of Foo2043
    | Bar

[<RequireQualifiedAccess>]
module Foo2044 =
    let foo: Foo2044 = Foo2044.Foo Foo2043.foo

    let tryGetFoo (foo: Foo2044) : Foo2043 option =
        match foo with
        | Foo2044.Foo foo -> Some foo
        | Foo2044.Bar -> None
