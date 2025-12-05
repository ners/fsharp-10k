namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3266 =
    | Foo of Foo3265
    | Bar

[<RequireQualifiedAccess>]
module Foo3266 =
    let foo: Foo3266 = Foo3266.Foo Foo3265.foo

    let tryGetFoo (foo: Foo3266) : Foo3265 option =
        match foo with
        | Foo3266.Foo foo -> Some foo
        | Foo3266.Bar -> None
