namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8458 = Foo of Foo8457 | Bar

[<RequireQualifiedAccess>]
module Foo8458 =
    let foo: Foo8458 = Foo8458.Foo Foo8457.foo
