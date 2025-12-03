namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2852 = Foo of Foo2851 | Bar

[<RequireQualifiedAccess>]
module Foo2852 =
    let foo: Foo2852 = Foo2852.Foo Foo2851.foo
