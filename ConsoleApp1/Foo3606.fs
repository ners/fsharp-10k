namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3606 =
    | Foo of Foo3605
    | Bar

[<RequireQualifiedAccess>]
module Foo3606 =
    let foo: Foo3606 = Foo3606.Foo Foo3605.foo

    let tryGetFoo (foo: Foo3606) : Foo3605 option =
        match foo with
        | Foo3606.Foo foo -> Some foo
        | Foo3606.Bar -> None
