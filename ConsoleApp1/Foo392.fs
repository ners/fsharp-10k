namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo392 =
    | Foo of Foo391
    | Bar

[<RequireQualifiedAccess>]
module Foo392 =
    let foo: Foo392 = Foo392.Foo Foo391.foo

    let tryGetFoo (foo: Foo392) : Foo391 option =
        match foo with
        | Foo392.Foo foo -> Some foo
        | Foo392.Bar -> None
