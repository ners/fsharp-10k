namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8848 = Foo of Foo8847 | Bar

[<RequireQualifiedAccess>]
module Foo8848 =
    let foo: Foo8848 = Foo8848.Foo Foo8847.foo
