namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1291 = Foo of Foo1290 | Bar

[<RequireQualifiedAccess>]
module Foo1291 =
    let foo: Foo1291 = Foo1291.Foo Foo1290.foo
