namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4356 =
    | Foo of Foo4355
    | Bar

[<RequireQualifiedAccess>]
module Foo4356 =
    let foo: Foo4356 = Foo4356.Foo Foo4355.foo

    let tryGetFoo (foo: Foo4356) : Foo4355 option =
        match foo with
        | Foo4356.Foo foo -> Some foo
        | Foo4356.Bar -> None
