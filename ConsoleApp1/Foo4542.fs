namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4542 =
    | Foo of Foo4541
    | Bar

[<RequireQualifiedAccess>]
module Foo4542 =
    let foo: Foo4542 = Foo4542.Foo Foo4541.foo

    let tryGetFoo (foo: Foo4542) : Foo4541 option =
        match foo with
        | Foo4542.Foo foo -> Some foo
        | Foo4542.Bar -> None
