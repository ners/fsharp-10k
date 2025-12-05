namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5604 =
    | Foo of Foo5603
    | Bar

[<RequireQualifiedAccess>]
module Foo5604 =
    let foo: Foo5604 = Foo5604.Foo Foo5603.foo

    let tryGetFoo (foo: Foo5604) : Foo5603 option =
        match foo with
        | Foo5604.Foo foo -> Some foo
        | Foo5604.Bar -> None
