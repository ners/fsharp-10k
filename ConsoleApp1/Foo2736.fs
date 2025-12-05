namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2736 =
    | Foo of Foo2735
    | Bar

[<RequireQualifiedAccess>]
module Foo2736 =
    let foo: Foo2736 = Foo2736.Foo Foo2735.foo

    let tryGetFoo (foo: Foo2736) : Foo2735 option =
        match foo with
        | Foo2736.Foo foo -> Some foo
        | Foo2736.Bar -> None
