namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4578 =
    | Foo of Foo4577
    | Bar

[<RequireQualifiedAccess>]
module Foo4578 =
    let foo: Foo4578 = Foo4578.Foo Foo4577.foo

    let tryGetFoo (foo: Foo4578) : Foo4577 option =
        match foo with
        | Foo4578.Foo foo -> Some foo
        | Foo4578.Bar -> None
