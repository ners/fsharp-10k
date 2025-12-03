namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8099 = Foo of Foo8098 | Bar

[<RequireQualifiedAccess>]
module Foo8099 =
    let foo: Foo8099 = Foo8099.Foo Foo8098.foo
