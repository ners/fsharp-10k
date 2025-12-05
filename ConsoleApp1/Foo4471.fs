namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4471 =
    | Foo of Foo4470
    | Bar

[<RequireQualifiedAccess>]
module Foo4471 =
    let foo: Foo4471 = Foo4471.Foo Foo4470.foo

    let tryGetFoo (foo: Foo4471) : Foo4470 option =
        match foo with
        | Foo4471.Foo foo -> Some foo
        | Foo4471.Bar -> None
