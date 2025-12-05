namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9155 =
    | Foo of Foo9154
    | Bar

[<RequireQualifiedAccess>]
module Foo9155 =
    let foo: Foo9155 = Foo9155.Foo Foo9154.foo

    let tryGetFoo (foo: Foo9155) : Foo9154 option =
        match foo with
        | Foo9155.Foo foo -> Some foo
        | Foo9155.Bar -> None
