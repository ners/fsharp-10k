namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6636 = Foo of Foo6635 | Bar

[<RequireQualifiedAccess>]
module Foo6636 =
    let foo: Foo6636 = Foo6636.Foo Foo6635.foo
