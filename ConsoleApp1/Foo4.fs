namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4 =
    | Foo of Foo3
    | Bar

[<RequireQualifiedAccess>]
module Foo4 =
    let foo: Foo4 = Foo4.Foo Foo3.foo

    let tryGetFoo (foo: Foo4) : Foo3 option =
        match foo with
        | Foo4.Foo foo -> Some foo
        | Foo4.Bar -> None
