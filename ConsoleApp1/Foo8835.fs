namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8835 = Foo of Foo8834 | Bar

[<RequireQualifiedAccess>]
module Foo8835 =
    let foo: Foo8835 = Foo8835.Foo Foo8834.foo
