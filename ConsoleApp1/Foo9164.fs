namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9164 =
    | Foo of Foo9163
    | Bar

[<RequireQualifiedAccess>]
module Foo9164 =
    let foo: Foo9164 = Foo9164.Foo Foo9163.foo

    let tryGetFoo (foo: Foo9164) : Foo9163 option =
        match foo with
        | Foo9164.Foo foo -> Some foo
        | Foo9164.Bar -> None
