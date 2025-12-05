namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2569 =
    | Foo of Foo2568
    | Bar

[<RequireQualifiedAccess>]
module Foo2569 =
    let foo: Foo2569 = Foo2569.Foo Foo2568.foo

    let tryGetFoo (foo: Foo2569) : Foo2568 option =
        match foo with
        | Foo2569.Foo foo -> Some foo
        | Foo2569.Bar -> None
