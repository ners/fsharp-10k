namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4849 =
    | Foo of Foo4848
    | Bar

[<RequireQualifiedAccess>]
module Foo4849 =
    let foo: Foo4849 = Foo4849.Foo Foo4848.foo

    let tryGetFoo (foo: Foo4849) : Foo4848 option =
        match foo with
        | Foo4849.Foo foo -> Some foo
        | Foo4849.Bar -> None
