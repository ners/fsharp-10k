namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4994 =
    | Foo of Foo4993
    | Bar

[<RequireQualifiedAccess>]
module Foo4994 =
    let foo: Foo4994 = Foo4994.Foo Foo4993.foo

    let tryGetFoo (foo: Foo4994) : Foo4993 option =
        match foo with
        | Foo4994.Foo foo -> Some foo
        | Foo4994.Bar -> None
