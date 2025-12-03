namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5915 = Foo of Foo5914 | Bar

[<RequireQualifiedAccess>]
module Foo5915 =
    let foo: Foo5915 = Foo5915.Foo Foo5914.foo
