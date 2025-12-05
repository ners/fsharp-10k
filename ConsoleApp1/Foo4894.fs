namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4894 =
    | Foo of Foo4893
    | Bar

[<RequireQualifiedAccess>]
module Foo4894 =
    let foo: Foo4894 = Foo4894.Foo Foo4893.foo

    let tryGetFoo (foo: Foo4894) : Foo4893 option =
        match foo with
        | Foo4894.Foo foo -> Some foo
        | Foo4894.Bar -> None
