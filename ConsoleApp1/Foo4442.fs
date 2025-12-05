namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4442 =
    | Foo of Foo4441
    | Bar

[<RequireQualifiedAccess>]
module Foo4442 =
    let foo: Foo4442 = Foo4442.Foo Foo4441.foo

    let tryGetFoo (foo: Foo4442) : Foo4441 option =
        match foo with
        | Foo4442.Foo foo -> Some foo
        | Foo4442.Bar -> None
