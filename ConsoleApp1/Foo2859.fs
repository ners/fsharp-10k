namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2859 = Foo of Foo2858 | Bar

[<RequireQualifiedAccess>]
module Foo2859 =
    let foo: Foo2859 = Foo2859.Foo Foo2858.foo
