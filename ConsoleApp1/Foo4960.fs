namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4960 =
    | Foo of Foo4959
    | Bar

[<RequireQualifiedAccess>]
module Foo4960 =
    let foo: Foo4960 = Foo4960.Foo Foo4959.foo

    let tryGetFoo (foo: Foo4960) : Foo4959 option =
        match foo with
        | Foo4960.Foo foo -> Some foo
        | Foo4960.Bar -> None
