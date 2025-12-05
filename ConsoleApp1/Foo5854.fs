namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5854 =
    | Foo of Foo5853
    | Bar

[<RequireQualifiedAccess>]
module Foo5854 =
    let foo: Foo5854 = Foo5854.Foo Foo5853.foo

    let tryGetFoo (foo: Foo5854) : Foo5853 option =
        match foo with
        | Foo5854.Foo foo -> Some foo
        | Foo5854.Bar -> None
