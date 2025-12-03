namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo668 = Foo of Foo667 | Bar

[<RequireQualifiedAccess>]
module Foo668 =
    let foo: Foo668 = Foo668.Foo Foo667.foo
