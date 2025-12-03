namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6915 = Foo of Foo6914 | Bar

[<RequireQualifiedAccess>]
module Foo6915 =
    let foo: Foo6915 = Foo6915.Foo Foo6914.foo
