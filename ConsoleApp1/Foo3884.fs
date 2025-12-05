namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3884 =
    | Foo of Foo3883
    | Bar

[<RequireQualifiedAccess>]
module Foo3884 =
    let foo: Foo3884 = Foo3884.Foo Foo3883.foo

    let tryGetFoo (foo: Foo3884) : Foo3883 option =
        match foo with
        | Foo3884.Foo foo -> Some foo
        | Foo3884.Bar -> None
