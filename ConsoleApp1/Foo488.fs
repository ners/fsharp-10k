namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo488 =
    | Foo of Foo487
    | Bar

[<RequireQualifiedAccess>]
module Foo488 =
    let foo: Foo488 = Foo488.Foo Foo487.foo

    let tryGetFoo (foo: Foo488) : Foo487 option =
        match foo with
        | Foo488.Foo foo -> Some foo
        | Foo488.Bar -> None
