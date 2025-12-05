namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2652 =
    | Foo of Foo2651
    | Bar

[<RequireQualifiedAccess>]
module Foo2652 =
    let foo: Foo2652 = Foo2652.Foo Foo2651.foo

    let tryGetFoo (foo: Foo2652) : Foo2651 option =
        match foo with
        | Foo2652.Foo foo -> Some foo
        | Foo2652.Bar -> None
