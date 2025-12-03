namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8457 = Foo of Foo8456 | Bar

[<RequireQualifiedAccess>]
module Foo8457 =
    let foo: Foo8457 = Foo8457.Foo Foo8456.foo
