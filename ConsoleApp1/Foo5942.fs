namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5942 =
    | Foo of Foo5941
    | Bar

[<RequireQualifiedAccess>]
module Foo5942 =
    let foo: Foo5942 = Foo5942.Foo Foo5941.foo

    let tryGetFoo (foo: Foo5942) : Foo5941 option =
        match foo with
        | Foo5942.Foo foo -> Some foo
        | Foo5942.Bar -> None
