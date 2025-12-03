namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2603 = Foo of Foo2602 | Bar

[<RequireQualifiedAccess>]
module Foo2603 =
    let foo: Foo2603 = Foo2603.Foo Foo2602.foo
