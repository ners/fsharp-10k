namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo756 =
    | Foo of Foo755
    | Bar

[<RequireQualifiedAccess>]
module Foo756 =
    let foo: Foo756 = Foo756.Foo Foo755.foo

    let tryGetFoo (foo: Foo756) : Foo755 option =
        match foo with
        | Foo756.Foo foo -> Some foo
        | Foo756.Bar -> None
