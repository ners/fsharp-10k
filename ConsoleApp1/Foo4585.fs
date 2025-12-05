namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4585 =
    | Foo of Foo4584
    | Bar

[<RequireQualifiedAccess>]
module Foo4585 =
    let foo: Foo4585 = Foo4585.Foo Foo4584.foo

    let tryGetFoo (foo: Foo4585) : Foo4584 option =
        match foo with
        | Foo4585.Foo foo -> Some foo
        | Foo4585.Bar -> None
