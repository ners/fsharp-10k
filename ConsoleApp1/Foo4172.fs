namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4172 =
    | Foo of Foo4171
    | Bar

[<RequireQualifiedAccess>]
module Foo4172 =
    let foo: Foo4172 = Foo4172.Foo Foo4171.foo

    let tryGetFoo (foo: Foo4172) : Foo4171 option =
        match foo with
        | Foo4172.Foo foo -> Some foo
        | Foo4172.Bar -> None
