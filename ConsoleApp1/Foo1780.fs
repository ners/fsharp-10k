namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1780 = Foo of Foo1779 | Bar

[<RequireQualifiedAccess>]
module Foo1780 =
    let foo: Foo1780 = Foo1780.Foo Foo1779.foo
