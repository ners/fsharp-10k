namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4235 =
    | Foo of Foo4234
    | Bar

[<RequireQualifiedAccess>]
module Foo4235 =
    let foo: Foo4235 = Foo4235.Foo Foo4234.foo

    let tryGetFoo (foo: Foo4235) : Foo4234 option =
        match foo with
        | Foo4235.Foo foo -> Some foo
        | Foo4235.Bar -> None
