namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1900 = Foo of Foo1899 | Bar

[<RequireQualifiedAccess>]
module Foo1900 =
    let foo: Foo1900 = Foo1900.Foo Foo1899.foo
