namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1216 = Foo of Foo1215 | Bar

[<RequireQualifiedAccess>]
module Foo1216 =
    let foo: Foo1216 = Foo1216.Foo Foo1215.foo
