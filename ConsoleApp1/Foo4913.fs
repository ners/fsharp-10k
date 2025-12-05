namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4913 =
    | Foo of Foo4912
    | Bar

[<RequireQualifiedAccess>]
module Foo4913 =
    let foo: Foo4913 = Foo4913.Foo Foo4912.foo

    let tryGetFoo (foo: Foo4913) : Foo4912 option =
        match foo with
        | Foo4913.Foo foo -> Some foo
        | Foo4913.Bar -> None
