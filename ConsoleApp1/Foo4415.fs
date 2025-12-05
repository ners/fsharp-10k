namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4415 =
    | Foo of Foo4414
    | Bar

[<RequireQualifiedAccess>]
module Foo4415 =
    let foo: Foo4415 = Foo4415.Foo Foo4414.foo

    let tryGetFoo (foo: Foo4415) : Foo4414 option =
        match foo with
        | Foo4415.Foo foo -> Some foo
        | Foo4415.Bar -> None
