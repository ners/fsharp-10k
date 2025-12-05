namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5120 =
    | Foo of Foo5119
    | Bar

[<RequireQualifiedAccess>]
module Foo5120 =
    let foo: Foo5120 = Foo5120.Foo Foo5119.foo

    let tryGetFoo (foo: Foo5120) : Foo5119 option =
        match foo with
        | Foo5120.Foo foo -> Some foo
        | Foo5120.Bar -> None
