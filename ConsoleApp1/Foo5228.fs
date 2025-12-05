namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5228 =
    | Foo of Foo5227
    | Bar

[<RequireQualifiedAccess>]
module Foo5228 =
    let foo: Foo5228 = Foo5228.Foo Foo5227.foo

    let tryGetFoo (foo: Foo5228) : Foo5227 option =
        match foo with
        | Foo5228.Foo foo -> Some foo
        | Foo5228.Bar -> None
