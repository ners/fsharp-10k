namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2853 = Foo of Foo2852 | Bar

[<RequireQualifiedAccess>]
module Foo2853 =
    let foo: Foo2853 = Foo2853.Foo Foo2852.foo
