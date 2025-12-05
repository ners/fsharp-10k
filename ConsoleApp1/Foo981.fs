namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo981 =
    | Foo of Foo980
    | Bar

[<RequireQualifiedAccess>]
module Foo981 =
    let foo: Foo981 = Foo981.Foo Foo980.foo

    let tryGetFoo (foo: Foo981) : Foo980 option =
        match foo with
        | Foo981.Foo foo -> Some foo
        | Foo981.Bar -> None
