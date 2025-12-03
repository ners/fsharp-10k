namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9882 = Foo of Foo9881 | Bar

[<RequireQualifiedAccess>]
module Foo9882 =
    let foo: Foo9882 = Foo9882.Foo Foo9881.foo
