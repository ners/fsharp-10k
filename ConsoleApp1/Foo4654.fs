namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4654 =
    | Foo of Foo4653
    | Bar

[<RequireQualifiedAccess>]
module Foo4654 =
    let foo: Foo4654 = Foo4654.Foo Foo4653.foo

    let tryGetFoo (foo: Foo4654) : Foo4653 option =
        match foo with
        | Foo4654.Foo foo -> Some foo
        | Foo4654.Bar -> None
