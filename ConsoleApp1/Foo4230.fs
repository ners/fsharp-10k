namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4230 =
    | Foo of Foo4229
    | Bar

[<RequireQualifiedAccess>]
module Foo4230 =
    let foo: Foo4230 = Foo4230.Foo Foo4229.foo

    let tryGetFoo (foo: Foo4230) : Foo4229 option =
        match foo with
        | Foo4230.Foo foo -> Some foo
        | Foo4230.Bar -> None
