namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4575 =
    | Foo of Foo4574
    | Bar

[<RequireQualifiedAccess>]
module Foo4575 =
    let foo: Foo4575 = Foo4575.Foo Foo4574.foo

    let tryGetFoo (foo: Foo4575) : Foo4574 option =
        match foo with
        | Foo4575.Foo foo -> Some foo
        | Foo4575.Bar -> None
