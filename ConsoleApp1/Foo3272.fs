namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3272 =
    | Foo of Foo3271
    | Bar

[<RequireQualifiedAccess>]
module Foo3272 =
    let foo: Foo3272 = Foo3272.Foo Foo3271.foo

    let tryGetFoo (foo: Foo3272) : Foo3271 option =
        match foo with
        | Foo3272.Foo foo -> Some foo
        | Foo3272.Bar -> None
