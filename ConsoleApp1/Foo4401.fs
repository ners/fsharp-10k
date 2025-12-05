namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4401 =
    | Foo of Foo4400
    | Bar

[<RequireQualifiedAccess>]
module Foo4401 =
    let foo: Foo4401 = Foo4401.Foo Foo4400.foo

    let tryGetFoo (foo: Foo4401) : Foo4400 option =
        match foo with
        | Foo4401.Foo foo -> Some foo
        | Foo4401.Bar -> None
