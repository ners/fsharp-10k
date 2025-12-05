namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4305 =
    | Foo of Foo4304
    | Bar

[<RequireQualifiedAccess>]
module Foo4305 =
    let foo: Foo4305 = Foo4305.Foo Foo4304.foo

    let tryGetFoo (foo: Foo4305) : Foo4304 option =
        match foo with
        | Foo4305.Foo foo -> Some foo
        | Foo4305.Bar -> None
