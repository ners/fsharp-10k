namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1838 = Foo of Foo1837 | Bar

[<RequireQualifiedAccess>]
module Foo1838 =
    let foo: Foo1838 = Foo1838.Foo Foo1837.foo
