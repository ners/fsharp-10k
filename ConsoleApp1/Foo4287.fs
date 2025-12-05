namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4287 =
    | Foo of Foo4286
    | Bar

[<RequireQualifiedAccess>]
module Foo4287 =
    let foo: Foo4287 = Foo4287.Foo Foo4286.foo

    let tryGetFoo (foo: Foo4287) : Foo4286 option =
        match foo with
        | Foo4287.Foo foo -> Some foo
        | Foo4287.Bar -> None
