namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4134 =
    | Foo of Foo4133
    | Bar

[<RequireQualifiedAccess>]
module Foo4134 =
    let foo: Foo4134 = Foo4134.Foo Foo4133.foo

    let tryGetFoo (foo: Foo4134) : Foo4133 option =
        match foo with
        | Foo4134.Foo foo -> Some foo
        | Foo4134.Bar -> None
