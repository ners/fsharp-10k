namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4179 =
    | Foo of Foo4178
    | Bar

[<RequireQualifiedAccess>]
module Foo4179 =
    let foo: Foo4179 = Foo4179.Foo Foo4178.foo

    let tryGetFoo (foo: Foo4179) : Foo4178 option =
        match foo with
        | Foo4179.Foo foo -> Some foo
        | Foo4179.Bar -> None
