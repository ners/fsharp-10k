namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5953 =
    | Foo of Foo5952
    | Bar

[<RequireQualifiedAccess>]
module Foo5953 =
    let foo: Foo5953 = Foo5953.Foo Foo5952.foo

    let tryGetFoo (foo: Foo5953) : Foo5952 option =
        match foo with
        | Foo5953.Foo foo -> Some foo
        | Foo5953.Bar -> None
