namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4610 =
    | Foo of Foo4609
    | Bar

[<RequireQualifiedAccess>]
module Foo4610 =
    let foo: Foo4610 = Foo4610.Foo Foo4609.foo

    let tryGetFoo (foo: Foo4610) : Foo4609 option =
        match foo with
        | Foo4610.Foo foo -> Some foo
        | Foo4610.Bar -> None
