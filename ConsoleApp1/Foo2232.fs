namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2232 =
    | Foo of Foo2231
    | Bar

[<RequireQualifiedAccess>]
module Foo2232 =
    let foo: Foo2232 = Foo2232.Foo Foo2231.foo

    let tryGetFoo (foo: Foo2232) : Foo2231 option =
        match foo with
        | Foo2232.Foo foo -> Some foo
        | Foo2232.Bar -> None
