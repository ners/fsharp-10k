namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9163 =
    | Foo of Foo9162
    | Bar

[<RequireQualifiedAccess>]
module Foo9163 =
    let foo: Foo9163 = Foo9163.Foo Foo9162.foo

    let tryGetFoo (foo: Foo9163) : Foo9162 option =
        match foo with
        | Foo9163.Foo foo -> Some foo
        | Foo9163.Bar -> None
