namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6104 = Foo of Foo6103 | Bar

[<RequireQualifiedAccess>]
module Foo6104 =
    let foo: Foo6104 = Foo6104.Foo Foo6103.foo
