namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6639 = Foo of Foo6638 | Bar

[<RequireQualifiedAccess>]
module Foo6639 =
    let foo: Foo6639 = Foo6639.Foo Foo6638.foo
