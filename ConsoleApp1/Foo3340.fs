namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3340 =
    | Foo of Foo3339
    | Bar

[<RequireQualifiedAccess>]
module Foo3340 =
    let foo: Foo3340 = Foo3340.Foo Foo3339.foo

    let tryGetFoo (foo: Foo3340) : Foo3339 option =
        match foo with
        | Foo3340.Foo foo -> Some foo
        | Foo3340.Bar -> None
