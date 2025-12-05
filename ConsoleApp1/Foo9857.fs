namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9857 =
    | Foo of Foo9856
    | Bar

[<RequireQualifiedAccess>]
module Foo9857 =
    let foo: Foo9857 = Foo9857.Foo Foo9856.foo

    let tryGetFoo (foo: Foo9857) : Foo9856 option =
        match foo with
        | Foo9857.Foo foo -> Some foo
        | Foo9857.Bar -> None
