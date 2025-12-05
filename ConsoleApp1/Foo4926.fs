namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4926 =
    | Foo of Foo4925
    | Bar

[<RequireQualifiedAccess>]
module Foo4926 =
    let foo: Foo4926 = Foo4926.Foo Foo4925.foo

    let tryGetFoo (foo: Foo4926) : Foo4925 option =
        match foo with
        | Foo4926.Foo foo -> Some foo
        | Foo4926.Bar -> None
