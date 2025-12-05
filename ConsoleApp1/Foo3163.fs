namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3163 =
    | Foo of Foo3162
    | Bar

[<RequireQualifiedAccess>]
module Foo3163 =
    let foo: Foo3163 = Foo3163.Foo Foo3162.foo

    let tryGetFoo (foo: Foo3163) : Foo3162 option =
        match foo with
        | Foo3163.Foo foo -> Some foo
        | Foo3163.Bar -> None
