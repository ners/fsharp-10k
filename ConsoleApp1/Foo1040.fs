namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1040 = Foo of Foo1039 | Bar

[<RequireQualifiedAccess>]
module Foo1040 =
    let foo: Foo1040 = Foo1040.Foo Foo1039.foo
