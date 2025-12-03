namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8244 = Foo of Foo8243 | Bar

[<RequireQualifiedAccess>]
module Foo8244 =
    let foo: Foo8244 = Foo8244.Foo Foo8243.foo
