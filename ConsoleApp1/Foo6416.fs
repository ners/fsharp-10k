namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6416 = Foo of Foo6415 | Bar

[<RequireQualifiedAccess>]
module Foo6416 =
    let foo: Foo6416 = Foo6416.Foo Foo6415.foo
