namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1839 = Foo of Foo1838 | Bar

[<RequireQualifiedAccess>]
module Foo1839 =
    let foo: Foo1839 = Foo1839.Foo Foo1838.foo
