namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4045 =
    | Foo of Foo4044
    | Bar

[<RequireQualifiedAccess>]
module Foo4045 =
    let foo: Foo4045 = Foo4045.Foo Foo4044.foo

    let tryGetFoo (foo: Foo4045) : Foo4044 option =
        match foo with
        | Foo4045.Foo foo -> Some foo
        | Foo4045.Bar -> None
