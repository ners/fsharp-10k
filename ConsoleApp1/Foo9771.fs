namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9771 = Foo of Foo9770 | Bar

[<RequireQualifiedAccess>]
module Foo9771 =
    let foo: Foo9771 = Foo9771.Foo Foo9770.foo
