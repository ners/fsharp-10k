namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2342 =
    | Foo of Foo2341
    | Bar

[<RequireQualifiedAccess>]
module Foo2342 =
    let foo: Foo2342 = Foo2342.Foo Foo2341.foo

    let tryGetFoo (foo: Foo2342) : Foo2341 option =
        match foo with
        | Foo2342.Foo foo -> Some foo
        | Foo2342.Bar -> None
