namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3 =
    | Foo of Foo2
    | Bar

[<RequireQualifiedAccess>]
module Foo3 =
    let foo: Foo3 = Foo3.Foo Foo2.foo

    let tryGetFoo (foo: Foo3) : Foo2 option =
        match foo with
        | Foo3.Foo foo -> Some foo
        | Foo3.Bar -> None
