namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2639 = Foo of Foo2638 | Bar

[<RequireQualifiedAccess>]
module Foo2639 =
    let foo: Foo2639 = Foo2639.Foo Foo2638.foo
