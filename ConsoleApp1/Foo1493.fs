namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1493 =
    | Foo of Foo1492
    | Bar

[<RequireQualifiedAccess>]
module Foo1493 =
    let foo: Foo1493 = Foo1493.Foo Foo1492.foo

    let tryGetFoo (foo: Foo1493) : Foo1492 option =
        match foo with
        | Foo1493.Foo foo -> Some foo
        | Foo1493.Bar -> None
