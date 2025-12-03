namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9793 = Foo of Foo9792 | Bar

[<RequireQualifiedAccess>]
module Foo9793 =
    let foo: Foo9793 = Foo9793.Foo Foo9792.foo
