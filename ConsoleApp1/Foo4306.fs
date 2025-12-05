namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4306 =
    | Foo of Foo4305
    | Bar

[<RequireQualifiedAccess>]
module Foo4306 =
    let foo: Foo4306 = Foo4306.Foo Foo4305.foo

    let tryGetFoo (foo: Foo4306) : Foo4305 option =
        match foo with
        | Foo4306.Foo foo -> Some foo
        | Foo4306.Bar -> None
