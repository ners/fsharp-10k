namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4139 =
    | Foo of Foo4138
    | Bar

[<RequireQualifiedAccess>]
module Foo4139 =
    let foo: Foo4139 = Foo4139.Foo Foo4138.foo

    let tryGetFoo (foo: Foo4139) : Foo4138 option =
        match foo with
        | Foo4139.Foo foo -> Some foo
        | Foo4139.Bar -> None
