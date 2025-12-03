namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8836 = Foo of Foo8835 | Bar

[<RequireQualifiedAccess>]
module Foo8836 =
    let foo: Foo8836 = Foo8836.Foo Foo8835.foo
