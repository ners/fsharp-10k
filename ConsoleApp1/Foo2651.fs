namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2651 =
    | Foo of Foo2650
    | Bar

[<RequireQualifiedAccess>]
module Foo2651 =
    let foo: Foo2651 = Foo2651.Foo Foo2650.foo

    let tryGetFoo (foo: Foo2651) : Foo2650 option =
        match foo with
        | Foo2651.Foo foo -> Some foo
        | Foo2651.Bar -> None
