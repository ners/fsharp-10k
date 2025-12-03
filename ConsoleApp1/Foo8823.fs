namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8823 = Foo of Foo8822 | Bar

[<RequireQualifiedAccess>]
module Foo8823 =
    let foo: Foo8823 = Foo8823.Foo Foo8822.foo
