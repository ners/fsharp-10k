namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4075 =
    | Foo of Foo4074
    | Bar

[<RequireQualifiedAccess>]
module Foo4075 =
    let foo: Foo4075 = Foo4075.Foo Foo4074.foo

    let tryGetFoo (foo: Foo4075) : Foo4074 option =
        match foo with
        | Foo4075.Foo foo -> Some foo
        | Foo4075.Bar -> None
