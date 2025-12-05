namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4370 =
    | Foo of Foo4369
    | Bar

[<RequireQualifiedAccess>]
module Foo4370 =
    let foo: Foo4370 = Foo4370.Foo Foo4369.foo

    let tryGetFoo (foo: Foo4370) : Foo4369 option =
        match foo with
        | Foo4370.Foo foo -> Some foo
        | Foo4370.Bar -> None
