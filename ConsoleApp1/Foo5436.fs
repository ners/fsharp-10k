namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5436 = Foo of Foo5435 | Bar

[<RequireQualifiedAccess>]
module Foo5436 =
    let foo: Foo5436 = Foo5436.Foo Foo5435.foo
