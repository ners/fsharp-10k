namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4718 =
    | Foo of Foo4717
    | Bar

[<RequireQualifiedAccess>]
module Foo4718 =
    let foo: Foo4718 = Foo4718.Foo Foo4717.foo

    let tryGetFoo (foo: Foo4718) : Foo4717 option =
        match foo with
        | Foo4718.Foo foo -> Some foo
        | Foo4718.Bar -> None
