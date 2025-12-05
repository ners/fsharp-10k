namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3271 =
    | Foo of Foo3270
    | Bar

[<RequireQualifiedAccess>]
module Foo3271 =
    let foo: Foo3271 = Foo3271.Foo Foo3270.foo

    let tryGetFoo (foo: Foo3271) : Foo3270 option =
        match foo with
        | Foo3271.Foo foo -> Some foo
        | Foo3271.Bar -> None
