namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5392 =
    | Foo of Foo5391
    | Bar

[<RequireQualifiedAccess>]
module Foo5392 =
    let foo: Foo5392 = Foo5392.Foo Foo5391.foo

    let tryGetFoo (foo: Foo5392) : Foo5391 option =
        match foo with
        | Foo5392.Foo foo -> Some foo
        | Foo5392.Bar -> None
