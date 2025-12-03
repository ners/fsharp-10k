namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo576 = Foo of Foo575 | Bar

[<RequireQualifiedAccess>]
module Foo576 =
    let foo: Foo576 = Foo576.Foo Foo575.foo
