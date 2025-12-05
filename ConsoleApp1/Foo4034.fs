namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4034 =
    | Foo of Foo4033
    | Bar

[<RequireQualifiedAccess>]
module Foo4034 =
    let foo: Foo4034 = Foo4034.Foo Foo4033.foo

    let tryGetFoo (foo: Foo4034) : Foo4033 option =
        match foo with
        | Foo4034.Foo foo -> Some foo
        | Foo4034.Bar -> None
