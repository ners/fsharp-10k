namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2105 = Foo of Foo2104 | Bar

[<RequireQualifiedAccess>]
module Foo2105 =
    let foo: Foo2105 = Foo2105.Foo Foo2104.foo
