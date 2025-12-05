namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9856 =
    | Foo of Foo9855
    | Bar

[<RequireQualifiedAccess>]
module Foo9856 =
    let foo: Foo9856 = Foo9856.Foo Foo9855.foo

    let tryGetFoo (foo: Foo9856) : Foo9855 option =
        match foo with
        | Foo9856.Foo foo -> Some foo
        | Foo9856.Bar -> None
