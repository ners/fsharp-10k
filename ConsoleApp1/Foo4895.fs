namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4895 =
    | Foo of Foo4894
    | Bar

[<RequireQualifiedAccess>]
module Foo4895 =
    let foo: Foo4895 = Foo4895.Foo Foo4894.foo

    let tryGetFoo (foo: Foo4895) : Foo4894 option =
        match foo with
        | Foo4895.Foo foo -> Some foo
        | Foo4895.Bar -> None
