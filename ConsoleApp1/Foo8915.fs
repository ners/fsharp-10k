namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8915 = Foo of Foo8914 | Bar

[<RequireQualifiedAccess>]
module Foo8915 =
    let foo: Foo8915 = Foo8915.Foo Foo8914.foo
