namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3267 =
    | Foo of Foo3266
    | Bar

[<RequireQualifiedAccess>]
module Foo3267 =
    let foo: Foo3267 = Foo3267.Foo Foo3266.foo

    let tryGetFoo (foo: Foo3267) : Foo3266 option =
        match foo with
        | Foo3267.Foo foo -> Some foo
        | Foo3267.Bar -> None
