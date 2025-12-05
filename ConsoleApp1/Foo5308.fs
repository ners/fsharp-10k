namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5308 =
    | Foo of Foo5307
    | Bar

[<RequireQualifiedAccess>]
module Foo5308 =
    let foo: Foo5308 = Foo5308.Foo Foo5307.foo

    let tryGetFoo (foo: Foo5308) : Foo5307 option =
        match foo with
        | Foo5308.Foo foo -> Some foo
        | Foo5308.Bar -> None
