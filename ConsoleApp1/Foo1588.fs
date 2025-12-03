namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1588 = Foo of Foo1587 | Bar

[<RequireQualifiedAccess>]
module Foo1588 =
    let foo: Foo1588 = Foo1588.Foo Foo1587.foo
