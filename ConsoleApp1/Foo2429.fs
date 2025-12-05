namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2429 =
    | Foo of Foo2428
    | Bar

[<RequireQualifiedAccess>]
module Foo2429 =
    let foo: Foo2429 = Foo2429.Foo Foo2428.foo

    let tryGetFoo (foo: Foo2429) : Foo2428 option =
        match foo with
        | Foo2429.Foo foo -> Some foo
        | Foo2429.Bar -> None
