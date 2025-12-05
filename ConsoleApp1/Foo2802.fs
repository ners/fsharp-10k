namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2802 =
    | Foo of Foo2801
    | Bar

[<RequireQualifiedAccess>]
module Foo2802 =
    let foo: Foo2802 = Foo2802.Foo Foo2801.foo

    let tryGetFoo (foo: Foo2802) : Foo2801 option =
        match foo with
        | Foo2802.Foo foo -> Some foo
        | Foo2802.Bar -> None
