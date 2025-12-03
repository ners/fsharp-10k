namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6635 = Foo of Foo6634 | Bar

[<RequireQualifiedAccess>]
module Foo6635 =
    let foo: Foo6635 = Foo6635.Foo Foo6634.foo
