namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4754 =
    | Foo of Foo4753
    | Bar

[<RequireQualifiedAccess>]
module Foo4754 =
    let foo: Foo4754 = Foo4754.Foo Foo4753.foo

    let tryGetFoo (foo: Foo4754) : Foo4753 option =
        match foo with
        | Foo4754.Foo foo -> Some foo
        | Foo4754.Bar -> None
