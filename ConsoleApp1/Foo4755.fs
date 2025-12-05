namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4755 =
    | Foo of Foo4754
    | Bar

[<RequireQualifiedAccess>]
module Foo4755 =
    let foo: Foo4755 = Foo4755.Foo Foo4754.foo

    let tryGetFoo (foo: Foo4755) : Foo4754 option =
        match foo with
        | Foo4755.Foo foo -> Some foo
        | Foo4755.Bar -> None
