namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5052 =
    | Foo of Foo5051
    | Bar

[<RequireQualifiedAccess>]
module Foo5052 =
    let foo: Foo5052 = Foo5052.Foo Foo5051.foo

    let tryGetFoo (foo: Foo5052) : Foo5051 option =
        match foo with
        | Foo5052.Foo foo -> Some foo
        | Foo5052.Bar -> None
