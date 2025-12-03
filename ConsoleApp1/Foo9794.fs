namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9794 = Foo of Foo9793 | Bar

[<RequireQualifiedAccess>]
module Foo9794 =
    let foo: Foo9794 = Foo9794.Foo Foo9793.foo
