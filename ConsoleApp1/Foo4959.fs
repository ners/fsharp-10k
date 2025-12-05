namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4959 =
    | Foo of Foo4958
    | Bar

[<RequireQualifiedAccess>]
module Foo4959 =
    let foo: Foo4959 = Foo4959.Foo Foo4958.foo

    let tryGetFoo (foo: Foo4959) : Foo4958 option =
        match foo with
        | Foo4959.Foo foo -> Some foo
        | Foo4959.Bar -> None
