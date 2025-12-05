namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2135 =
    | Foo of Foo2134
    | Bar

[<RequireQualifiedAccess>]
module Foo2135 =
    let foo: Foo2135 = Foo2135.Foo Foo2134.foo

    let tryGetFoo (foo: Foo2135) : Foo2134 option =
        match foo with
        | Foo2135.Foo foo -> Some foo
        | Foo2135.Bar -> None
