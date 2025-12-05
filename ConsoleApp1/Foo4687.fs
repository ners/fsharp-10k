namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4687 =
    | Foo of Foo4686
    | Bar

[<RequireQualifiedAccess>]
module Foo4687 =
    let foo: Foo4687 = Foo4687.Foo Foo4686.foo

    let tryGetFoo (foo: Foo4687) : Foo4686 option =
        match foo with
        | Foo4687.Foo foo -> Some foo
        | Foo4687.Bar -> None
