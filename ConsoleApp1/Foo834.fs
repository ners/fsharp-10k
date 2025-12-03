namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo834 = Foo of Foo833 | Bar

[<RequireQualifiedAccess>]
module Foo834 =
    let foo: Foo834 = Foo834.Foo Foo833.foo
