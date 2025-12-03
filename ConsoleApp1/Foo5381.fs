namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5381 = Foo of Foo5380 | Bar

[<RequireQualifiedAccess>]
module Foo5381 =
    let foo: Foo5381 = Foo5381.Foo Foo5380.foo
