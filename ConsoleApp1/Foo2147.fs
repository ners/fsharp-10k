namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2147 = Foo of Foo2146 | Bar

[<RequireQualifiedAccess>]
module Foo2147 =
    let foo: Foo2147 = Foo2147.Foo Foo2146.foo
