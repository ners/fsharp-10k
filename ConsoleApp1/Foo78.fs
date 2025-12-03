namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo78 = Foo of Foo77 | Bar

[<RequireQualifiedAccess>]
module Foo78 =
    let foo: Foo78 = Foo78.Foo Foo77.foo
