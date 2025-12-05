namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2303 =
    | Foo of Foo2302
    | Bar

[<RequireQualifiedAccess>]
module Foo2303 =
    let foo: Foo2303 = Foo2303.Foo Foo2302.foo

    let tryGetFoo (foo: Foo2303) : Foo2302 option =
        match foo with
        | Foo2303.Foo foo -> Some foo
        | Foo2303.Bar -> None
