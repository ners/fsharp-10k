namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8034 = Foo of Foo8033 | Bar

[<RequireQualifiedAccess>]
module Foo8034 =
    let foo: Foo8034 = Foo8034.Foo Foo8033.foo
