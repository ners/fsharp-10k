namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4709 =
    | Foo of Foo4708
    | Bar

[<RequireQualifiedAccess>]
module Foo4709 =
    let foo: Foo4709 = Foo4709.Foo Foo4708.foo

    let tryGetFoo (foo: Foo4709) : Foo4708 option =
        match foo with
        | Foo4709.Foo foo -> Some foo
        | Foo4709.Bar -> None
