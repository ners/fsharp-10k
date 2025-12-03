namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6836 = Foo of Foo6835 | Bar

[<RequireQualifiedAccess>]
module Foo6836 =
    let foo: Foo6836 = Foo6836.Foo Foo6835.foo
