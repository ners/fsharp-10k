namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2570 =
    | Foo of Foo2569
    | Bar

[<RequireQualifiedAccess>]
module Foo2570 =
    let foo: Foo2570 = Foo2570.Foo Foo2569.foo

    let tryGetFoo (foo: Foo2570) : Foo2569 option =
        match foo with
        | Foo2570.Foo foo -> Some foo
        | Foo2570.Bar -> None
