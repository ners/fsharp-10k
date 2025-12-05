namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4795 =
    | Foo of Foo4794
    | Bar

[<RequireQualifiedAccess>]
module Foo4795 =
    let foo: Foo4795 = Foo4795.Foo Foo4794.foo

    let tryGetFoo (foo: Foo4795) : Foo4794 option =
        match foo with
        | Foo4795.Foo foo -> Some foo
        | Foo4795.Bar -> None
