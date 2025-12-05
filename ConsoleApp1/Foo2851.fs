namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2851 =
    | Foo of Foo2850
    | Bar

[<RequireQualifiedAccess>]
module Foo2851 =
    let foo: Foo2851 = Foo2851.Foo Foo2850.foo

    let tryGetFoo (foo: Foo2851) : Foo2850 option =
        match foo with
        | Foo2851.Foo foo -> Some foo
        | Foo2851.Bar -> None
