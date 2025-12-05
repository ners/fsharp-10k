namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo834 =
    | Foo of Foo833
    | Bar

[<RequireQualifiedAccess>]
module Foo834 =
    let foo: Foo834 = Foo834.Foo Foo833.foo

    let tryGetFoo (foo: Foo834) : Foo833 option =
        match foo with
        | Foo834.Foo foo -> Some foo
        | Foo834.Bar -> None
