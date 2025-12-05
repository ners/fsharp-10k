namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4480 =
    | Foo of Foo4479
    | Bar

[<RequireQualifiedAccess>]
module Foo4480 =
    let foo: Foo4480 = Foo4480.Foo Foo4479.foo

    let tryGetFoo (foo: Foo4480) : Foo4479 option =
        match foo with
        | Foo4480.Foo foo -> Some foo
        | Foo4480.Bar -> None
