namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4140 =
    | Foo of Foo4139
    | Bar

[<RequireQualifiedAccess>]
module Foo4140 =
    let foo: Foo4140 = Foo4140.Foo Foo4139.foo

    let tryGetFoo (foo: Foo4140) : Foo4139 option =
        match foo with
        | Foo4140.Foo foo -> Some foo
        | Foo4140.Bar -> None
