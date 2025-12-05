namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4526 =
    | Foo of Foo4525
    | Bar

[<RequireQualifiedAccess>]
module Foo4526 =
    let foo: Foo4526 = Foo4526.Foo Foo4525.foo

    let tryGetFoo (foo: Foo4526) : Foo4525 option =
        match foo with
        | Foo4526.Foo foo -> Some foo
        | Foo4526.Bar -> None
