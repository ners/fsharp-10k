namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1906 = Foo of Foo1905 | Bar

[<RequireQualifiedAccess>]
module Foo1906 =
    let foo: Foo1906 = Foo1906.Foo Foo1905.foo
