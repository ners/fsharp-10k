namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8845 = Foo of Foo8844 | Bar

[<RequireQualifiedAccess>]
module Foo8845 =
    let foo: Foo8845 = Foo8845.Foo Foo8844.foo
