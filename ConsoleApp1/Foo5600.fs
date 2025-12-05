namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5600 =
    | Foo of Foo5599
    | Bar

[<RequireQualifiedAccess>]
module Foo5600 =
    let foo: Foo5600 = Foo5600.Foo Foo5599.foo

    let tryGetFoo (foo: Foo5600) : Foo5599 option =
        match foo with
        | Foo5600.Foo foo -> Some foo
        | Foo5600.Bar -> None
