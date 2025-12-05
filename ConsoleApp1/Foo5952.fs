namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5952 =
    | Foo of Foo5951
    | Bar

[<RequireQualifiedAccess>]
module Foo5952 =
    let foo: Foo5952 = Foo5952.Foo Foo5951.foo

    let tryGetFoo (foo: Foo5952) : Foo5951 option =
        match foo with
        | Foo5952.Foo foo -> Some foo
        | Foo5952.Bar -> None
