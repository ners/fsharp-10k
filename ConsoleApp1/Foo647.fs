namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo647 = Foo of Foo646 | Bar

[<RequireQualifiedAccess>]
module Foo647 =
    let foo: Foo647 = Foo647.Foo Foo646.foo
