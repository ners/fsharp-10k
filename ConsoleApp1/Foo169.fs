namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo169 =
    | Foo of Foo168
    | Bar

[<RequireQualifiedAccess>]
module Foo169 =
    let foo: Foo169 = Foo169.Foo Foo168.foo

    let tryGetFoo (foo: Foo169) : Foo168 option =
        match foo with
        | Foo169.Foo foo -> Some foo
        | Foo169.Bar -> None
