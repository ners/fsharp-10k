namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4144 =
    | Foo of Foo4143
    | Bar

[<RequireQualifiedAccess>]
module Foo4144 =
    let foo: Foo4144 = Foo4144.Foo Foo4143.foo

    let tryGetFoo (foo: Foo4144) : Foo4143 option =
        match foo with
        | Foo4144.Foo foo -> Some foo
        | Foo4144.Bar -> None
