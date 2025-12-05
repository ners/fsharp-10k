namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4212 =
    | Foo of Foo4211
    | Bar

[<RequireQualifiedAccess>]
module Foo4212 =
    let foo: Foo4212 = Foo4212.Foo Foo4211.foo

    let tryGetFoo (foo: Foo4212) : Foo4211 option =
        match foo with
        | Foo4212.Foo foo -> Some foo
        | Foo4212.Bar -> None
