namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3479 =
    | Foo of Foo3478
    | Bar

[<RequireQualifiedAccess>]
module Foo3479 =
    let foo: Foo3479 = Foo3479.Foo Foo3478.foo

    let tryGetFoo (foo: Foo3479) : Foo3478 option =
        match foo with
        | Foo3479.Foo foo -> Some foo
        | Foo3479.Bar -> None
