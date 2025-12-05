namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2134 =
    | Foo of Foo2133
    | Bar

[<RequireQualifiedAccess>]
module Foo2134 =
    let foo: Foo2134 = Foo2134.Foo Foo2133.foo

    let tryGetFoo (foo: Foo2134) : Foo2133 option =
        match foo with
        | Foo2134.Foo foo -> Some foo
        | Foo2134.Bar -> None
