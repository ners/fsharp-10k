namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1772 = Foo of Foo1771 | Bar

[<RequireQualifiedAccess>]
module Foo1772 =
    let foo: Foo1772 = Foo1772.Foo Foo1771.foo
