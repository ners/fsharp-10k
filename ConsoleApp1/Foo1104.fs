namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1104 = Foo of Foo1103 | Bar

[<RequireQualifiedAccess>]
module Foo1104 =
    let foo: Foo1104 = Foo1104.Foo Foo1103.foo
