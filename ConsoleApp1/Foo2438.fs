namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2438 =
    | Foo of Foo2437
    | Bar

[<RequireQualifiedAccess>]
module Foo2438 =
    let foo: Foo2438 = Foo2438.Foo Foo2437.foo

    let tryGetFoo (foo: Foo2438) : Foo2437 option =
        match foo with
        | Foo2438.Foo foo -> Some foo
        | Foo2438.Bar -> None
