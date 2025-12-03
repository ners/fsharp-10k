namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo62 = Foo of Foo61 | Bar

[<RequireQualifiedAccess>]
module Foo62 =
    let foo: Foo62 = Foo62.Foo Foo61.foo
