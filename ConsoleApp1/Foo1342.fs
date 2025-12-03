namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1342 = Foo of Foo1341 | Bar

[<RequireQualifiedAccess>]
module Foo1342 =
    let foo: Foo1342 = Foo1342.Foo Foo1341.foo
