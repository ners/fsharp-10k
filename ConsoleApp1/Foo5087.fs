namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5087 =
    | Foo of Foo5086
    | Bar

[<RequireQualifiedAccess>]
module Foo5087 =
    let foo: Foo5087 = Foo5087.Foo Foo5086.foo

    let tryGetFoo (foo: Foo5087) : Foo5086 option =
        match foo with
        | Foo5087.Foo foo -> Some foo
        | Foo5087.Bar -> None
