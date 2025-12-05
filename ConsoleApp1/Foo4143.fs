namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4143 =
    | Foo of Foo4142
    | Bar

[<RequireQualifiedAccess>]
module Foo4143 =
    let foo: Foo4143 = Foo4143.Foo Foo4142.foo

    let tryGetFoo (foo: Foo4143) : Foo4142 option =
        match foo with
        | Foo4143.Foo foo -> Some foo
        | Foo4143.Bar -> None
