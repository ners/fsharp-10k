namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4850 =
    | Foo of Foo4849
    | Bar

[<RequireQualifiedAccess>]
module Foo4850 =
    let foo: Foo4850 = Foo4850.Foo Foo4849.foo

    let tryGetFoo (foo: Foo4850) : Foo4849 option =
        match foo with
        | Foo4850.Foo foo -> Some foo
        | Foo4850.Bar -> None
