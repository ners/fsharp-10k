namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5970 =
    | Foo of Foo5969
    | Bar

[<RequireQualifiedAccess>]
module Foo5970 =
    let foo: Foo5970 = Foo5970.Foo Foo5969.foo

    let tryGetFoo (foo: Foo5970) : Foo5969 option =
        match foo with
        | Foo5970.Foo foo -> Some foo
        | Foo5970.Bar -> None
