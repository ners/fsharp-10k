namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5157 =
    | Foo of Foo5156
    | Bar

[<RequireQualifiedAccess>]
module Foo5157 =
    let foo: Foo5157 = Foo5157.Foo Foo5156.foo

    let tryGetFoo (foo: Foo5157) : Foo5156 option =
        match foo with
        | Foo5157.Foo foo -> Some foo
        | Foo5157.Bar -> None
