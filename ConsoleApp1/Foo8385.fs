namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8385 = Foo of Foo8384 | Bar

[<RequireQualifiedAccess>]
module Foo8385 =
    let foo: Foo8385 = Foo8385.Foo Foo8384.foo
