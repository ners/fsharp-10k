namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5817 =
    | Foo of Foo5816
    | Bar

[<RequireQualifiedAccess>]
module Foo5817 =
    let foo: Foo5817 = Foo5817.Foo Foo5816.foo

    let tryGetFoo (foo: Foo5817) : Foo5816 option =
        match foo with
        | Foo5817.Foo foo -> Some foo
        | Foo5817.Bar -> None
