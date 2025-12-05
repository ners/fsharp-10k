namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4262 =
    | Foo of Foo4261
    | Bar

[<RequireQualifiedAccess>]
module Foo4262 =
    let foo: Foo4262 = Foo4262.Foo Foo4261.foo

    let tryGetFoo (foo: Foo4262) : Foo4261 option =
        match foo with
        | Foo4262.Foo foo -> Some foo
        | Foo4262.Bar -> None
