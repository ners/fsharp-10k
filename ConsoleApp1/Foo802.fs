namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo802 =
    | Foo of Foo801
    | Bar

[<RequireQualifiedAccess>]
module Foo802 =
    let foo: Foo802 = Foo802.Foo Foo801.foo

    let tryGetFoo (foo: Foo802) : Foo801 option =
        match foo with
        | Foo802.Foo foo -> Some foo
        | Foo802.Bar -> None
