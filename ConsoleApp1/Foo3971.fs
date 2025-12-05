namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3971 =
    | Foo of Foo3970
    | Bar

[<RequireQualifiedAccess>]
module Foo3971 =
    let foo: Foo3971 = Foo3971.Foo Foo3970.foo

    let tryGetFoo (foo: Foo3971) : Foo3970 option =
        match foo with
        | Foo3971.Foo foo -> Some foo
        | Foo3971.Bar -> None
