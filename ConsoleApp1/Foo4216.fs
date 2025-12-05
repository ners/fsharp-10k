namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4216 =
    | Foo of Foo4215
    | Bar

[<RequireQualifiedAccess>]
module Foo4216 =
    let foo: Foo4216 = Foo4216.Foo Foo4215.foo

    let tryGetFoo (foo: Foo4216) : Foo4215 option =
        match foo with
        | Foo4216.Foo foo -> Some foo
        | Foo4216.Bar -> None
