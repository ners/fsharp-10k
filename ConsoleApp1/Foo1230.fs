namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1230 = Foo of Foo1229 | Bar

[<RequireQualifiedAccess>]
module Foo1230 =
    let foo: Foo1230 = Foo1230.Foo Foo1229.foo
