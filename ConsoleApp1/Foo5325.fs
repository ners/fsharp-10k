namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5325 =
    | Foo of Foo5324
    | Bar

[<RequireQualifiedAccess>]
module Foo5325 =
    let foo: Foo5325 = Foo5325.Foo Foo5324.foo

    let tryGetFoo (foo: Foo5325) : Foo5324 option =
        match foo with
        | Foo5325.Foo foo -> Some foo
        | Foo5325.Bar -> None
