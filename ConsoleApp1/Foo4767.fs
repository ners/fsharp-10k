namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4767 =
    | Foo of Foo4766
    | Bar

[<RequireQualifiedAccess>]
module Foo4767 =
    let foo: Foo4767 = Foo4767.Foo Foo4766.foo

    let tryGetFoo (foo: Foo4767) : Foo4766 option =
        match foo with
        | Foo4767.Foo foo -> Some foo
        | Foo4767.Bar -> None
