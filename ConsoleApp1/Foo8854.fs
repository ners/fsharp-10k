namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8854 = Foo of Foo8853 | Bar

[<RequireQualifiedAccess>]
module Foo8854 =
    let foo: Foo8854 = Foo8854.Foo Foo8853.foo
