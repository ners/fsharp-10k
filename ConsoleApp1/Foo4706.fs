namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4706 =
    | Foo of Foo4705
    | Bar

[<RequireQualifiedAccess>]
module Foo4706 =
    let foo: Foo4706 = Foo4706.Foo Foo4705.foo

    let tryGetFoo (foo: Foo4706) : Foo4705 option =
        match foo with
        | Foo4706.Foo foo -> Some foo
        | Foo4706.Bar -> None
