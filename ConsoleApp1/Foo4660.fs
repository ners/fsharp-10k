namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4660 =
    | Foo of Foo4659
    | Bar

[<RequireQualifiedAccess>]
module Foo4660 =
    let foo: Foo4660 = Foo4660.Foo Foo4659.foo

    let tryGetFoo (foo: Foo4660) : Foo4659 option =
        match foo with
        | Foo4660.Foo foo -> Some foo
        | Foo4660.Bar -> None
