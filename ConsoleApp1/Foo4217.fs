namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4217 =
    | Foo of Foo4216
    | Bar

[<RequireQualifiedAccess>]
module Foo4217 =
    let foo: Foo4217 = Foo4217.Foo Foo4216.foo

    let tryGetFoo (foo: Foo4217) : Foo4216 option =
        match foo with
        | Foo4217.Foo foo -> Some foo
        | Foo4217.Bar -> None
