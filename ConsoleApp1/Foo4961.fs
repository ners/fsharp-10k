namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4961 =
    | Foo of Foo4960
    | Bar

[<RequireQualifiedAccess>]
module Foo4961 =
    let foo: Foo4961 = Foo4961.Foo Foo4960.foo

    let tryGetFoo (foo: Foo4961) : Foo4960 option =
        match foo with
        | Foo4961.Foo foo -> Some foo
        | Foo4961.Bar -> None
