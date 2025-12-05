namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5731 =
    | Foo of Foo5730
    | Bar

[<RequireQualifiedAccess>]
module Foo5731 =
    let foo: Foo5731 = Foo5731.Foo Foo5730.foo

    let tryGetFoo (foo: Foo5731) : Foo5730 option =
        match foo with
        | Foo5731.Foo foo -> Some foo
        | Foo5731.Bar -> None
