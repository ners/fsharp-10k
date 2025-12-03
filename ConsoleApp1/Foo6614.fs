namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6614 = Foo of Foo6613 | Bar

[<RequireQualifiedAccess>]
module Foo6614 =
    let foo: Foo6614 = Foo6614.Foo Foo6613.foo
