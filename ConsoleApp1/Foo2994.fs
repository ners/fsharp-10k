namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2994 =
    | Foo of Foo2993
    | Bar

[<RequireQualifiedAccess>]
module Foo2994 =
    let foo: Foo2994 = Foo2994.Foo Foo2993.foo

    let tryGetFoo (foo: Foo2994) : Foo2993 option =
        match foo with
        | Foo2994.Foo foo -> Some foo
        | Foo2994.Bar -> None
