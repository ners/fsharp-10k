namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2823 = Foo of Foo2822 | Bar

[<RequireQualifiedAccess>]
module Foo2823 =
    let foo: Foo2823 = Foo2823.Foo Foo2822.foo
