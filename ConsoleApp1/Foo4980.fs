namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4980 =
    | Foo of Foo4979
    | Bar

[<RequireQualifiedAccess>]
module Foo4980 =
    let foo: Foo4980 = Foo4980.Foo Foo4979.foo

    let tryGetFoo (foo: Foo4980) : Foo4979 option =
        match foo with
        | Foo4980.Foo foo -> Some foo
        | Foo4980.Bar -> None
