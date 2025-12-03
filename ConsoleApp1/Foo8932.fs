namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8932 = Foo of Foo8931 | Bar

[<RequireQualifiedAccess>]
module Foo8932 =
    let foo: Foo8932 = Foo8932.Foo Foo8931.foo
