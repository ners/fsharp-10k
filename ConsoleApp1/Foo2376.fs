namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2376 =
    | Foo of Foo2375
    | Bar

[<RequireQualifiedAccess>]
module Foo2376 =
    let foo: Foo2376 = Foo2376.Foo Foo2375.foo

    let tryGetFoo (foo: Foo2376) : Foo2375 option =
        match foo with
        | Foo2376.Foo foo -> Some foo
        | Foo2376.Bar -> None
