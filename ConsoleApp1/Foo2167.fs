namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2167 = Foo of Foo2166 | Bar

[<RequireQualifiedAccess>]
module Foo2167 =
    let foo: Foo2167 = Foo2167.Foo Foo2166.foo
