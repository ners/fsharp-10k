namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6733 = Foo of Foo6732 | Bar

[<RequireQualifiedAccess>]
module Foo6733 =
    let foo: Foo6733 = Foo6733.Foo Foo6732.foo
