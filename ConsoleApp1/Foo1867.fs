namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1867 = Foo of Foo1866 | Bar

[<RequireQualifiedAccess>]
module Foo1867 =
    let foo: Foo1867 = Foo1867.Foo Foo1866.foo
