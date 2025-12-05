namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5905 =
    | Foo of Foo5904
    | Bar

[<RequireQualifiedAccess>]
module Foo5905 =
    let foo: Foo5905 = Foo5905.Foo Foo5904.foo

    let tryGetFoo (foo: Foo5905) : Foo5904 option =
        match foo with
        | Foo5905.Foo foo -> Some foo
        | Foo5905.Bar -> None
