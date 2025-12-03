namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8392 = Foo of Foo8391 | Bar

[<RequireQualifiedAccess>]
module Foo8392 =
    let foo: Foo8392 = Foo8392.Foo Foo8391.foo
