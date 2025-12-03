namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2835 = Foo of Foo2834 | Bar

[<RequireQualifiedAccess>]
module Foo2835 =
    let foo: Foo2835 = Foo2835.Foo Foo2834.foo
