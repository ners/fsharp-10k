namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3242 =
    | Foo of Foo3241
    | Bar

[<RequireQualifiedAccess>]
module Foo3242 =
    let foo: Foo3242 = Foo3242.Foo Foo3241.foo

    let tryGetFoo (foo: Foo3242) : Foo3241 option =
        match foo with
        | Foo3242.Foo foo -> Some foo
        | Foo3242.Bar -> None
