namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1215 = Foo of Foo1214 | Bar

[<RequireQualifiedAccess>]
module Foo1215 =
    let foo: Foo1215 = Foo1215.Foo Foo1214.foo
