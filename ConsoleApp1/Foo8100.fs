namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8100 = Foo of Foo8099 | Bar

[<RequireQualifiedAccess>]
module Foo8100 =
    let foo: Foo8100 = Foo8100.Foo Foo8099.foo
