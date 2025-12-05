namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo168 =
    | Foo of Foo167
    | Bar

[<RequireQualifiedAccess>]
module Foo168 =
    let foo: Foo168 = Foo168.Foo Foo167.foo

    let tryGetFoo (foo: Foo168) : Foo167 option =
        match foo with
        | Foo168.Foo foo -> Some foo
        | Foo168.Bar -> None
