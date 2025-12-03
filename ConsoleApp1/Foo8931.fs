namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8931 = Foo of Foo8930 | Bar

[<RequireQualifiedAccess>]
module Foo8931 =
    let foo: Foo8931 = Foo8931.Foo Foo8930.foo
