namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3493 =
    | Foo of Foo3492
    | Bar

[<RequireQualifiedAccess>]
module Foo3493 =
    let foo: Foo3493 = Foo3493.Foo Foo3492.foo

    let tryGetFoo (foo: Foo3493) : Foo3492 option =
        match foo with
        | Foo3493.Foo foo -> Some foo
        | Foo3493.Bar -> None
