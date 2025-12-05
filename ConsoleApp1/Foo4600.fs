namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4600 =
    | Foo of Foo4599
    | Bar

[<RequireQualifiedAccess>]
module Foo4600 =
    let foo: Foo4600 = Foo4600.Foo Foo4599.foo

    let tryGetFoo (foo: Foo4600) : Foo4599 option =
        match foo with
        | Foo4600.Foo foo -> Some foo
        | Foo4600.Bar -> None
