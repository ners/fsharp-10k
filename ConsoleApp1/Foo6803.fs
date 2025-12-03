namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6803 = Foo of Foo6802 | Bar

[<RequireQualifiedAccess>]
module Foo6803 =
    let foo: Foo6803 = Foo6803.Foo Foo6802.foo
