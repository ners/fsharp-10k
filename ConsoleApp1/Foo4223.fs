namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4223 =
    | Foo of Foo4222
    | Bar

[<RequireQualifiedAccess>]
module Foo4223 =
    let foo: Foo4223 = Foo4223.Foo Foo4222.foo

    let tryGetFoo (foo: Foo4223) : Foo4222 option =
        match foo with
        | Foo4223.Foo foo -> Some foo
        | Foo4223.Bar -> None
