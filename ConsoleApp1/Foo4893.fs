namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4893 =
    | Foo of Foo4892
    | Bar

[<RequireQualifiedAccess>]
module Foo4893 =
    let foo: Foo4893 = Foo4893.Foo Foo4892.foo

    let tryGetFoo (foo: Foo4893) : Foo4892 option =
        match foo with
        | Foo4893.Foo foo -> Some foo
        | Foo4893.Bar -> None
