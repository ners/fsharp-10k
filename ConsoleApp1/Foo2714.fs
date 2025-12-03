namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2714 = Foo of Foo2713 | Bar

[<RequireQualifiedAccess>]
module Foo2714 =
    let foo: Foo2714 = Foo2714.Foo Foo2713.foo
