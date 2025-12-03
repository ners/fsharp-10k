namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8213 = Foo of Foo8212 | Bar

[<RequireQualifiedAccess>]
module Foo8213 =
    let foo: Foo8213 = Foo8213.Foo Foo8212.foo
