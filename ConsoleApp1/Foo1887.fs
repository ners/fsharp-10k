namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1887 = Foo of Foo1886 | Bar

[<RequireQualifiedAccess>]
module Foo1887 =
    let foo: Foo1887 = Foo1887.Foo Foo1886.foo
