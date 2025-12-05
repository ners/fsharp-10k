namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4582 =
    | Foo of Foo4581
    | Bar

[<RequireQualifiedAccess>]
module Foo4582 =
    let foo: Foo4582 = Foo4582.Foo Foo4581.foo

    let tryGetFoo (foo: Foo4582) : Foo4581 option =
        match foo with
        | Foo4582.Foo foo -> Some foo
        | Foo4582.Bar -> None
