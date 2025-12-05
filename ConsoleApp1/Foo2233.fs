namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2233 =
    | Foo of Foo2232
    | Bar

[<RequireQualifiedAccess>]
module Foo2233 =
    let foo: Foo2233 = Foo2233.Foo Foo2232.foo

    let tryGetFoo (foo: Foo2233) : Foo2232 option =
        match foo with
        | Foo2233.Foo foo -> Some foo
        | Foo2233.Bar -> None
