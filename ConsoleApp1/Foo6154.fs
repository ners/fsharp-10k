namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6154 = Foo of Foo6153 | Bar

[<RequireQualifiedAccess>]
module Foo6154 =
    let foo: Foo6154 = Foo6154.Foo Foo6153.foo
