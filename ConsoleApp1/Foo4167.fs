namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4167 =
    | Foo of Foo4166
    | Bar

[<RequireQualifiedAccess>]
module Foo4167 =
    let foo: Foo4167 = Foo4167.Foo Foo4166.foo

    let tryGetFoo (foo: Foo4167) : Foo4166 option =
        match foo with
        | Foo4167.Foo foo -> Some foo
        | Foo4167.Bar -> None
