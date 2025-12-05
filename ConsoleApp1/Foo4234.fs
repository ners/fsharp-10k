namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4234 =
    | Foo of Foo4233
    | Bar

[<RequireQualifiedAccess>]
module Foo4234 =
    let foo: Foo4234 = Foo4234.Foo Foo4233.foo

    let tryGetFoo (foo: Foo4234) : Foo4233 option =
        match foo with
        | Foo4234.Foo foo -> Some foo
        | Foo4234.Bar -> None
