namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo139 = Foo of Foo138 | Bar

[<RequireQualifiedAccess>]
module Foo139 =
    let foo: Foo139 = Foo139.Foo Foo138.foo
