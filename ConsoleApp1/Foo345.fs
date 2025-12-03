namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo345 = Foo of Foo344 | Bar

[<RequireQualifiedAccess>]
module Foo345 =
    let foo: Foo345 = Foo345.Foo Foo344.foo
