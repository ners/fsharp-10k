namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5193 =
    | Foo of Foo5192
    | Bar

[<RequireQualifiedAccess>]
module Foo5193 =
    let foo: Foo5193 = Foo5193.Foo Foo5192.foo

    let tryGetFoo (foo: Foo5193) : Foo5192 option =
        match foo with
        | Foo5193.Foo foo -> Some foo
        | Foo5193.Bar -> None
