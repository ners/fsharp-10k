namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4569 =
    | Foo of Foo4568
    | Bar

[<RequireQualifiedAccess>]
module Foo4569 =
    let foo: Foo4569 = Foo4569.Foo Foo4568.foo

    let tryGetFoo (foo: Foo4569) : Foo4568 option =
        match foo with
        | Foo4569.Foo foo -> Some foo
        | Foo4569.Bar -> None
