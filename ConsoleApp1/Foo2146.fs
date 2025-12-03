namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2146 = Foo of Foo2145 | Bar

[<RequireQualifiedAccess>]
module Foo2146 =
    let foo: Foo2146 = Foo2146.Foo Foo2145.foo
