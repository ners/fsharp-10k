namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4047 =
    | Foo of Foo4046
    | Bar

[<RequireQualifiedAccess>]
module Foo4047 =
    let foo: Foo4047 = Foo4047.Foo Foo4046.foo

    let tryGetFoo (foo: Foo4047) : Foo4046 option =
        match foo with
        | Foo4047.Foo foo -> Some foo
        | Foo4047.Bar -> None
