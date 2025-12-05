namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4241 =
    | Foo of Foo4240
    | Bar

[<RequireQualifiedAccess>]
module Foo4241 =
    let foo: Foo4241 = Foo4241.Foo Foo4240.foo

    let tryGetFoo (foo: Foo4241) : Foo4240 option =
        match foo with
        | Foo4241.Foo foo -> Some foo
        | Foo4241.Bar -> None
