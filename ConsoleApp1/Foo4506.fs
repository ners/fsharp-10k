namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4506 =
    | Foo of Foo4505
    | Bar

[<RequireQualifiedAccess>]
module Foo4506 =
    let foo: Foo4506 = Foo4506.Foo Foo4505.foo

    let tryGetFoo (foo: Foo4506) : Foo4505 option =
        match foo with
        | Foo4506.Foo foo -> Some foo
        | Foo4506.Bar -> None
