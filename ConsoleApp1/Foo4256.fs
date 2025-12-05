namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4256 =
    | Foo of Foo4255
    | Bar

[<RequireQualifiedAccess>]
module Foo4256 =
    let foo: Foo4256 = Foo4256.Foo Foo4255.foo

    let tryGetFoo (foo: Foo4256) : Foo4255 option =
        match foo with
        | Foo4256.Foo foo -> Some foo
        | Foo4256.Bar -> None
