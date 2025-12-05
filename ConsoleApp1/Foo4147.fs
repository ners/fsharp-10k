namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4147 =
    | Foo of Foo4146
    | Bar

[<RequireQualifiedAccess>]
module Foo4147 =
    let foo: Foo4147 = Foo4147.Foo Foo4146.foo

    let tryGetFoo (foo: Foo4147) : Foo4146 option =
        match foo with
        | Foo4147.Foo foo -> Some foo
        | Foo4147.Bar -> None
