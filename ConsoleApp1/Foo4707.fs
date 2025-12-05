namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4707 =
    | Foo of Foo4706
    | Bar

[<RequireQualifiedAccess>]
module Foo4707 =
    let foo: Foo4707 = Foo4707.Foo Foo4706.foo

    let tryGetFoo (foo: Foo4707) : Foo4706 option =
        match foo with
        | Foo4707.Foo foo -> Some foo
        | Foo4707.Bar -> None
