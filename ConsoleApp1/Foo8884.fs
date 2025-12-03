namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8884 = Foo of Foo8883 | Bar

[<RequireQualifiedAccess>]
module Foo8884 =
    let foo: Foo8884 = Foo8884.Foo Foo8883.foo
