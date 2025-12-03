namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2743 = Foo of Foo2742 | Bar

[<RequireQualifiedAccess>]
module Foo2743 =
    let foo: Foo2743 = Foo2743.Foo Foo2742.foo
