namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4180 =
    | Foo of Foo4179
    | Bar

[<RequireQualifiedAccess>]
module Foo4180 =
    let foo: Foo4180 = Foo4180.Foo Foo4179.foo

    let tryGetFoo (foo: Foo4180) : Foo4179 option =
        match foo with
        | Foo4180.Foo foo -> Some foo
        | Foo4180.Bar -> None
