namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3085 =
    | Foo of Foo3084
    | Bar

[<RequireQualifiedAccess>]
module Foo3085 =
    let foo: Foo3085 = Foo3085.Foo Foo3084.foo

    let tryGetFoo (foo: Foo3085) : Foo3084 option =
        match foo with
        | Foo3085.Foo foo -> Some foo
        | Foo3085.Bar -> None
