namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4640 =
    | Foo of Foo4639
    | Bar

[<RequireQualifiedAccess>]
module Foo4640 =
    let foo: Foo4640 = Foo4640.Foo Foo4639.foo

    let tryGetFoo (foo: Foo4640) : Foo4639 option =
        match foo with
        | Foo4640.Foo foo -> Some foo
        | Foo4640.Bar -> None
