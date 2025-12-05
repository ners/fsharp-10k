namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4925 =
    | Foo of Foo4924
    | Bar

[<RequireQualifiedAccess>]
module Foo4925 =
    let foo: Foo4925 = Foo4925.Foo Foo4924.foo

    let tryGetFoo (foo: Foo4925) : Foo4924 option =
        match foo with
        | Foo4925.Foo foo -> Some foo
        | Foo4925.Bar -> None
