namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3541 =
    | Foo of Foo3540
    | Bar

[<RequireQualifiedAccess>]
module Foo3541 =
    let foo: Foo3541 = Foo3541.Foo Foo3540.foo

    let tryGetFoo (foo: Foo3541) : Foo3540 option =
        match foo with
        | Foo3541.Foo foo -> Some foo
        | Foo3541.Bar -> None
