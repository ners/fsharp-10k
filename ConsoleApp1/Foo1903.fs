namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1903 = Foo of Foo1902 | Bar

[<RequireQualifiedAccess>]
module Foo1903 =
    let foo: Foo1903 = Foo1903.Foo Foo1902.foo
