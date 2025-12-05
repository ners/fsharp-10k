namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3217 =
    | Foo of Foo3216
    | Bar

[<RequireQualifiedAccess>]
module Foo3217 =
    let foo: Foo3217 = Foo3217.Foo Foo3216.foo

    let tryGetFoo (foo: Foo3217) : Foo3216 option =
        match foo with
        | Foo3217.Foo foo -> Some foo
        | Foo3217.Bar -> None
