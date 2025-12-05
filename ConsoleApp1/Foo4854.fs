namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4854 =
    | Foo of Foo4853
    | Bar

[<RequireQualifiedAccess>]
module Foo4854 =
    let foo: Foo4854 = Foo4854.Foo Foo4853.foo

    let tryGetFoo (foo: Foo4854) : Foo4853 option =
        match foo with
        | Foo4854.Foo foo -> Some foo
        | Foo4854.Bar -> None
