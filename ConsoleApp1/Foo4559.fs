namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4559 =
    | Foo of Foo4558
    | Bar

[<RequireQualifiedAccess>]
module Foo4559 =
    let foo: Foo4559 = Foo4559.Foo Foo4558.foo

    let tryGetFoo (foo: Foo4559) : Foo4558 option =
        match foo with
        | Foo4559.Foo foo -> Some foo
        | Foo4559.Bar -> None
