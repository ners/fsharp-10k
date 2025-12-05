namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3315 =
    | Foo of Foo3314
    | Bar

[<RequireQualifiedAccess>]
module Foo3315 =
    let foo: Foo3315 = Foo3315.Foo Foo3314.foo

    let tryGetFoo (foo: Foo3315) : Foo3314 option =
        match foo with
        | Foo3315.Foo foo -> Some foo
        | Foo3315.Bar -> None
