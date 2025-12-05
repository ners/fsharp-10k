namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4171 =
    | Foo of Foo4170
    | Bar

[<RequireQualifiedAccess>]
module Foo4171 =
    let foo: Foo4171 = Foo4171.Foo Foo4170.foo

    let tryGetFoo (foo: Foo4171) : Foo4170 option =
        match foo with
        | Foo4171.Foo foo -> Some foo
        | Foo4171.Bar -> None
