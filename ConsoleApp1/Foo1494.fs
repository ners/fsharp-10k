namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1494 =
    | Foo of Foo1493
    | Bar

[<RequireQualifiedAccess>]
module Foo1494 =
    let foo: Foo1494 = Foo1494.Foo Foo1493.foo

    let tryGetFoo (foo: Foo1494) : Foo1493 option =
        match foo with
        | Foo1494.Foo foo -> Some foo
        | Foo1494.Bar -> None
