namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6436 = Foo of Foo6435 | Bar

[<RequireQualifiedAccess>]
module Foo6436 =
    let foo: Foo6436 = Foo6436.Foo Foo6435.foo
