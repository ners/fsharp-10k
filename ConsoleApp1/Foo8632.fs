namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8632 = Foo of Foo8631 | Bar

[<RequireQualifiedAccess>]
module Foo8632 =
    let foo: Foo8632 = Foo8632.Foo Foo8631.foo
