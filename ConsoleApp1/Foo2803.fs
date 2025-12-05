namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2803 =
    | Foo of Foo2802
    | Bar

[<RequireQualifiedAccess>]
module Foo2803 =
    let foo: Foo2803 = Foo2803.Foo Foo2802.foo

    let tryGetFoo (foo: Foo2803) : Foo2802 option =
        match foo with
        | Foo2803.Foo foo -> Some foo
        | Foo2803.Bar -> None
