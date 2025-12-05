namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3424 =
    | Foo of Foo3423
    | Bar

[<RequireQualifiedAccess>]
module Foo3424 =
    let foo: Foo3424 = Foo3424.Foo Foo3423.foo

    let tryGetFoo (foo: Foo3424) : Foo3423 option =
        match foo with
        | Foo3424.Foo foo -> Some foo
        | Foo3424.Bar -> None
