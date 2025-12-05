namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4117 =
    | Foo of Foo4116
    | Bar

[<RequireQualifiedAccess>]
module Foo4117 =
    let foo: Foo4117 = Foo4117.Foo Foo4116.foo

    let tryGetFoo (foo: Foo4117) : Foo4116 option =
        match foo with
        | Foo4117.Foo foo -> Some foo
        | Foo4117.Bar -> None
