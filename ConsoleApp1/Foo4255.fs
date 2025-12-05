namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4255 =
    | Foo of Foo4254
    | Bar

[<RequireQualifiedAccess>]
module Foo4255 =
    let foo: Foo4255 = Foo4255.Foo Foo4254.foo

    let tryGetFoo (foo: Foo4255) : Foo4254 option =
        match foo with
        | Foo4255.Foo foo -> Some foo
        | Foo4255.Bar -> None
