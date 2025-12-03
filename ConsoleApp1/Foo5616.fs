namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5616 = Foo of Foo5615 | Bar

[<RequireQualifiedAccess>]
module Foo5616 =
    let foo: Foo5616 = Foo5616.Foo Foo5615.foo
