namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4352 =
    | Foo of Foo4351
    | Bar

[<RequireQualifiedAccess>]
module Foo4352 =
    let foo: Foo4352 = Foo4352.Foo Foo4351.foo

    let tryGetFoo (foo: Foo4352) : Foo4351 option =
        match foo with
        | Foo4352.Foo foo -> Some foo
        | Foo4352.Bar -> None
