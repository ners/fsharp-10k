namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3756 =
    | Foo of Foo3755
    | Bar

[<RequireQualifiedAccess>]
module Foo3756 =
    let foo: Foo3756 = Foo3756.Foo Foo3755.foo

    let tryGetFoo (foo: Foo3756) : Foo3755 option =
        match foo with
        | Foo3756.Foo foo -> Some foo
        | Foo3756.Bar -> None
