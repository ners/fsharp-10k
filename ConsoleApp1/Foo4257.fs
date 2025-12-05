namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4257 =
    | Foo of Foo4256
    | Bar

[<RequireQualifiedAccess>]
module Foo4257 =
    let foo: Foo4257 = Foo4257.Foo Foo4256.foo

    let tryGetFoo (foo: Foo4257) : Foo4256 option =
        match foo with
        | Foo4257.Foo foo -> Some foo
        | Foo4257.Bar -> None
