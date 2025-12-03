namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2775 = Foo of Foo2774 | Bar

[<RequireQualifiedAccess>]
module Foo2775 =
    let foo: Foo2775 = Foo2775.Foo Foo2774.foo
