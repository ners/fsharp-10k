namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5226 =
    | Foo of Foo5225
    | Bar

[<RequireQualifiedAccess>]
module Foo5226 =
    let foo: Foo5226 = Foo5226.Foo Foo5225.foo

    let tryGetFoo (foo: Foo5226) : Foo5225 option =
        match foo with
        | Foo5226.Foo foo -> Some foo
        | Foo5226.Bar -> None
