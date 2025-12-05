namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5218 =
    | Foo of Foo5217
    | Bar

[<RequireQualifiedAccess>]
module Foo5218 =
    let foo: Foo5218 = Foo5218.Foo Foo5217.foo

    let tryGetFoo (foo: Foo5218) : Foo5217 option =
        match foo with
        | Foo5218.Foo foo -> Some foo
        | Foo5218.Bar -> None
