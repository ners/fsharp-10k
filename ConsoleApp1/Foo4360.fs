namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4360 =
    | Foo of Foo4359
    | Bar

[<RequireQualifiedAccess>]
module Foo4360 =
    let foo: Foo4360 = Foo4360.Foo Foo4359.foo

    let tryGetFoo (foo: Foo4360) : Foo4359 option =
        match foo with
        | Foo4360.Foo foo -> Some foo
        | Foo4360.Bar -> None
