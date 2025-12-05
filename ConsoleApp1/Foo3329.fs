namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3329 =
    | Foo of Foo3328
    | Bar

[<RequireQualifiedAccess>]
module Foo3329 =
    let foo: Foo3329 = Foo3329.Foo Foo3328.foo

    let tryGetFoo (foo: Foo3329) : Foo3328 option =
        match foo with
        | Foo3329.Foo foo -> Some foo
        | Foo3329.Bar -> None
