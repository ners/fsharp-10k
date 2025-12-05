namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4146 =
    | Foo of Foo4145
    | Bar

[<RequireQualifiedAccess>]
module Foo4146 =
    let foo: Foo4146 = Foo4146.Foo Foo4145.foo

    let tryGetFoo (foo: Foo4146) : Foo4145 option =
        match foo with
        | Foo4146.Foo foo -> Some foo
        | Foo4146.Bar -> None
