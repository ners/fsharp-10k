namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2343 =
    | Foo of Foo2342
    | Bar

[<RequireQualifiedAccess>]
module Foo2343 =
    let foo: Foo2343 = Foo2343.Foo Foo2342.foo

    let tryGetFoo (foo: Foo2343) : Foo2342 option =
        match foo with
        | Foo2343.Foo foo -> Some foo
        | Foo2343.Bar -> None
