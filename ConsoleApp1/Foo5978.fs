namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5978 =
    | Foo of Foo5977
    | Bar

[<RequireQualifiedAccess>]
module Foo5978 =
    let foo: Foo5978 = Foo5978.Foo Foo5977.foo

    let tryGetFoo (foo: Foo5978) : Foo5977 option =
        match foo with
        | Foo5978.Foo foo -> Some foo
        | Foo5978.Bar -> None
