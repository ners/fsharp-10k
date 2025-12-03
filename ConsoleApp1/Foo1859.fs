namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1859 = Foo of Foo1858 | Bar

[<RequireQualifiedAccess>]
module Foo1859 =
    let foo: Foo1859 = Foo1859.Foo Foo1858.foo
