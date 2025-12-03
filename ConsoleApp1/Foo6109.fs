namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6109 = Foo of Foo6108 | Bar

[<RequireQualifiedAccess>]
module Foo6109 =
    let foo: Foo6109 = Foo6109.Foo Foo6108.foo
