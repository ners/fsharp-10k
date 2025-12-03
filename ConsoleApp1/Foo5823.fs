namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5823 = Foo of Foo5822 | Bar

[<RequireQualifiedAccess>]
module Foo5823 =
    let foo: Foo5823 = Foo5823.Foo Foo5822.foo
