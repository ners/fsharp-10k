namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3086 =
    | Foo of Foo3085
    | Bar

[<RequireQualifiedAccess>]
module Foo3086 =
    let foo: Foo3086 = Foo3086.Foo Foo3085.foo

    let tryGetFoo (foo: Foo3086) : Foo3085 option =
        match foo with
        | Foo3086.Foo foo -> Some foo
        | Foo3086.Bar -> None
