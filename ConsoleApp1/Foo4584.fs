namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4584 =
    | Foo of Foo4583
    | Bar

[<RequireQualifiedAccess>]
module Foo4584 =
    let foo: Foo4584 = Foo4584.Foo Foo4583.foo

    let tryGetFoo (foo: Foo4584) : Foo4583 option =
        match foo with
        | Foo4584.Foo foo -> Some foo
        | Foo4584.Bar -> None
