namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4675 =
    | Foo of Foo4674
    | Bar

[<RequireQualifiedAccess>]
module Foo4675 =
    let foo: Foo4675 = Foo4675.Foo Foo4674.foo

    let tryGetFoo (foo: Foo4675) : Foo4674 option =
        match foo with
        | Foo4675.Foo foo -> Some foo
        | Foo4675.Bar -> None
