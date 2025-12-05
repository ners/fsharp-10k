namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4052 =
    | Foo of Foo4051
    | Bar

[<RequireQualifiedAccess>]
module Foo4052 =
    let foo: Foo4052 = Foo4052.Foo Foo4051.foo

    let tryGetFoo (foo: Foo4052) : Foo4051 option =
        match foo with
        | Foo4052.Foo foo -> Some foo
        | Foo4052.Bar -> None
