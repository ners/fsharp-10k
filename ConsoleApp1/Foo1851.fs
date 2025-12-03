namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1851 = Foo of Foo1850 | Bar

[<RequireQualifiedAccess>]
module Foo1851 =
    let foo: Foo1851 = Foo1851.Foo Foo1850.foo
