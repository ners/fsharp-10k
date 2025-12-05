namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4974 =
    | Foo of Foo4973
    | Bar

[<RequireQualifiedAccess>]
module Foo4974 =
    let foo: Foo4974 = Foo4974.Foo Foo4973.foo

    let tryGetFoo (foo: Foo4974) : Foo4973 option =
        match foo with
        | Foo4974.Foo foo -> Some foo
        | Foo4974.Bar -> None
