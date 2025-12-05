namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo835 =
    | Foo of Foo834
    | Bar

[<RequireQualifiedAccess>]
module Foo835 =
    let foo: Foo835 = Foo835.Foo Foo834.foo

    let tryGetFoo (foo: Foo835) : Foo834 option =
        match foo with
        | Foo835.Foo foo -> Some foo
        | Foo835.Bar -> None
