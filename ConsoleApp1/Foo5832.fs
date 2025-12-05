namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5832 =
    | Foo of Foo5831
    | Bar

[<RequireQualifiedAccess>]
module Foo5832 =
    let foo: Foo5832 = Foo5832.Foo Foo5831.foo

    let tryGetFoo (foo: Foo5832) : Foo5831 option =
        match foo with
        | Foo5832.Foo foo -> Some foo
        | Foo5832.Bar -> None
