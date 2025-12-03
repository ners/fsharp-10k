namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1907 = Foo of Foo1906 | Bar

[<RequireQualifiedAccess>]
module Foo1907 =
    let foo: Foo1907 = Foo1907.Foo Foo1906.foo
