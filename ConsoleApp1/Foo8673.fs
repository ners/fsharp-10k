namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8673 = Foo of Foo8672 | Bar

[<RequireQualifiedAccess>]
module Foo8673 =
    let foo: Foo8673 = Foo8673.Foo Foo8672.foo
