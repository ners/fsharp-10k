namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3237 =
    | Foo of Foo3236
    | Bar

[<RequireQualifiedAccess>]
module Foo3237 =
    let foo: Foo3237 = Foo3237.Foo Foo3236.foo

    let tryGetFoo (foo: Foo3237) : Foo3236 option =
        match foo with
        | Foo3237.Foo foo -> Some foo
        | Foo3237.Bar -> None
