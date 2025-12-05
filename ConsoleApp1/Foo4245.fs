namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4245 =
    | Foo of Foo4244
    | Bar

[<RequireQualifiedAccess>]
module Foo4245 =
    let foo: Foo4245 = Foo4245.Foo Foo4244.foo

    let tryGetFoo (foo: Foo4245) : Foo4244 option =
        match foo with
        | Foo4245.Foo foo -> Some foo
        | Foo4245.Bar -> None
