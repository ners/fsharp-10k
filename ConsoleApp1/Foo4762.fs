namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4762 =
    | Foo of Foo4761
    | Bar

[<RequireQualifiedAccess>]
module Foo4762 =
    let foo: Foo4762 = Foo4762.Foo Foo4761.foo

    let tryGetFoo (foo: Foo4762) : Foo4761 option =
        match foo with
        | Foo4762.Foo foo -> Some foo
        | Foo4762.Bar -> None
