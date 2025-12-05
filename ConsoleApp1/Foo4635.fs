namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4635 =
    | Foo of Foo4634
    | Bar

[<RequireQualifiedAccess>]
module Foo4635 =
    let foo: Foo4635 = Foo4635.Foo Foo4634.foo

    let tryGetFoo (foo: Foo4635) : Foo4634 option =
        match foo with
        | Foo4635.Foo foo -> Some foo
        | Foo4635.Bar -> None
