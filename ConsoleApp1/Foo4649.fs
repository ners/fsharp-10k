namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4649 =
    | Foo of Foo4648
    | Bar

[<RequireQualifiedAccess>]
module Foo4649 =
    let foo: Foo4649 = Foo4649.Foo Foo4648.foo

    let tryGetFoo (foo: Foo4649) : Foo4648 option =
        match foo with
        | Foo4649.Foo foo -> Some foo
        | Foo4649.Bar -> None
