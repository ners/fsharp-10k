namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5025 =
    | Foo of Foo5024
    | Bar

[<RequireQualifiedAccess>]
module Foo5025 =
    let foo: Foo5025 = Foo5025.Foo Foo5024.foo

    let tryGetFoo (foo: Foo5025) : Foo5024 option =
        match foo with
        | Foo5025.Foo foo -> Some foo
        | Foo5025.Bar -> None
