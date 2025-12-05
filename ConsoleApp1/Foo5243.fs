namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5243 =
    | Foo of Foo5242
    | Bar

[<RequireQualifiedAccess>]
module Foo5243 =
    let foo: Foo5243 = Foo5243.Foo Foo5242.foo

    let tryGetFoo (foo: Foo5243) : Foo5242 option =
        match foo with
        | Foo5243.Foo foo -> Some foo
        | Foo5243.Bar -> None
