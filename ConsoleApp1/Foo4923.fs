namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4923 =
    | Foo of Foo4922
    | Bar

[<RequireQualifiedAccess>]
module Foo4923 =
    let foo: Foo4923 = Foo4923.Foo Foo4922.foo

    let tryGetFoo (foo: Foo4923) : Foo4922 option =
        match foo with
        | Foo4923.Foo foo -> Some foo
        | Foo4923.Bar -> None
